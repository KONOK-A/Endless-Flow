using System;
using System.Collections.Generic;
using Games.MainModule.FSM.States;
using Games.MainModule.Scripts.Model;
using Games.MainModule.Scripts.UI;
using UnityEngine;
using XFABManager;
using XFFSM;

namespace Games.MainModule.Scripts.Controller
{
    public class GameController : XFGameFramework.Controller
    {
        private const string FlowName = "GameState";
        private const string StateParameter = "State";

        private readonly HashSet<object> _pauseOwners = new();
        private FSMController _flow;
        private GameModel _model;
        private bool _switching;
        private GameState? _queuedState;
        private bool _slowMotion;
        private float _normalFixedStep;
        private string _menuError;

        internal bool FlowRunning => _flow != null;
        internal TipPanel RecoveryDialog => ((MainModule)Module).RecoveryDialog;
        internal bool MenuReady { private get; set; }
        private bool CanStartGame => MenuReady && !_switching && IsInState(nameof(GameState.Menu));
        internal bool LeavingForMenu => _queuedState == GameState.Menu;
        internal bool PreparationCancelled { get; private set; }
        internal BattleStart StartMode { get; private set; }
        internal bool IsBattleActive => !_switching && EndReason == BattleEndReason.None &&
                                        IsInState(nameof(GameState.Playing));
        internal bool CanOperateBattle => IsBattleActive && _pauseOwners.Count == 0;
        internal bool CanClaimSkillReward => IsBattleActive || CanFinish(BattleEndReason.Victory);
        internal BattleEndReason EndReason { get; private set; }
        internal bool ResultSaveFailed { get; private set; }

        public int ReleaseMagicCount => _model.releaseMagicCount;
        public int KillEnemyCount => _model.killEnemyCount;
        public int TransCount => _model.transCount;
        public bool IsFirst => _model.isFirst;

        internal void StartFlow()
        {
            if (_flow != null)
                return;

            _model = Module.GetModel<GameModel>();
            _normalFixedStep = Time.fixedDeltaTime;
            var asset = AssetBundleManager.LoadAsset<RuntimeFSMController>(Module.ProjectName, FlowName);
            if (asset == null)
                throw new InvalidOperationException("无法加载 GameState 状态机。");

            _flow = FSMController.StartupFSM(FlowName, asset, this);
        }

        public override void OnExit()
        {
            if (FlowRunning)
                FSMController.RemoveFSM(FlowName);
            _flow = null;
            Time.timeScale = 1f;
            RestorePhysicsStep();
        }

        public void StartNewGame()
        {
            if (CanStartGame)
                StartBattle(BattleStart.New);
        }

        public void ContinueGame()
        {
            if (CanStartGame)
                StartBattle(BattleStart.Continue);
        }

        public void RestartGame()
        {
            if (!_switching && IsInState(nameof(GameState.Result)))
                StartBattle(BattleStart.Restart);
        }

        public void ReturnToMenu(string error = null)
        {
            if (IsInState(nameof(GameState.Preparing)))
            {
                // Single-scene loads cannot be cancelled. Let this load settle before starting Menu.
                PreparationCancelled = true;
                _menuError ??= error;
            }
            else if (IsInState(nameof(GameState.Playing)) || IsInState(nameof(GameState.Finishing)) ||
                     IsInState(nameof(GameState.Result)))
            {
                _menuError ??= error;
                SwitchTo(GameState.Menu);
            }
        }

        internal string TakeMenuError()
        {
            var error = _menuError;
            _menuError = null;
            return error;
        }

        private void StartBattle(BattleStart mode)
        {
            StartMode = mode;
            PreparationCancelled = false;
            SwitchTo(GameState.Preparing);
        }

    internal void ResetBattle()
        {
            _model.ResetBattleCounters();
            Module.LoadController<ElementController>().ResetRedistribution();
            EndReason = BattleEndReason.None;
            ResultSaveFailed = false;
        }

        internal void CompletePreparation(string error)
        {
            if (!IsInState(nameof(GameState.Preparing)))
                return;

            if (PreparationCancelled || !string.IsNullOrEmpty(error))
            {
                _menuError ??= error;
                SwitchTo(GameState.Menu);
                return;
            }

            SwitchTo(GameState.Playing);
        }

        internal void SetPaused(object owner, bool paused)
        {
            if (!paused)
                _pauseOwners.Remove(owner);
            else if (IsInState(nameof(GameState.Playing)) || CanFinish(BattleEndReason.Victory))
                _pauseOwners.Add(owner);

            if (IsBattleActive)
                RefreshBattleTimeScale();
        }

        internal void SetBattleSlowMotion(bool slow)
        {
            _slowMotion = slow && CanOperateBattle;
            if (IsBattleActive)
                RefreshBattleTimeScale();
        }

        internal void ClearBattlePauses()
        {
            _pauseOwners.Clear();
            _slowMotion = false;
            RestorePhysicsStep();
        }

        private void RefreshBattleTimeScale()
        {
            var scale = _pauseOwners.Count > 0 ? 0f : _slowMotion ? 0.1f : 1f;
            Time.timeScale = scale;
            if (_normalFixedStep > 0f)
                Time.fixedDeltaTime = scale == 0f ? _normalFixedStep : _normalFixedStep * scale;
        }

        private void RestorePhysicsStep()
        {
            if (_normalFixedStep > 0f)
                Time.fixedDeltaTime = _normalFixedStep;
        }

        internal void BeginAnchorEnd()
        {
            // The save already succeeded. Lock the battle even if a pause owner was added.
            if (IsBattleActive)
                BeginFinishing(BattleEndReason.Anchor);
        }

        internal void FinishBattle()
        {
            if (IsBattleActive)
                BeginFinishing(BattleEndReason.Victory);
        }

        internal void Defeat()
        {
            if (!IsBattleActive)
                return;

            EndReason = BattleEndReason.Defeat;
            SwitchTo(GameState.Result);
        }

        private void BeginFinishing(BattleEndReason reason)
        {
            EndReason = reason;
            Time.timeScale = 0f;
            RestorePhysicsStep();
            SwitchTo(GameState.Finishing);
        }

        internal void CompleteAnchorEnd()
        {
            if (CanFinish(BattleEndReason.Anchor))
                SwitchTo(GameState.Result);
        }

        internal void CompleteVictory()
        {
            if (CanFinish(BattleEndReason.Victory) &&
                !Module.LoadController<SkillRewardController>().HasSkillRewards)
                SwitchTo(GameState.Result);
        }

        internal void RetryResultSave()
        {
            if (EndReason == BattleEndReason.Victory && !LeavingForMenu && IsInState(nameof(GameState.Result)))
                ResultSaveFailed = !Module.LoadController<SaveLoadController>().TrySaveMagicArchive();
        }

        public void AddReleaseMagicCount()
        {
            // Anchor locks battle inside Skill.Release(); the casting code records its cost afterward.
            if (IsBattleActive || CanFinish(BattleEndReason.Anchor))
                _model.releaseMagicCount++;
        }

        public void AddTransCount(int count)
        {
            if (IsBattleActive || CanFinish(BattleEndReason.Anchor))
                _model.transCount += count;
        }

        public void AddKillEnemyCount()
        {
            if (IsBattleActive)
                _model.killEnemyCount++;
        }

        public void SetFirstState(bool isFirst)
        {
            _model.isFirst = isFirst;
        }

        private bool CanFinish(BattleEndReason reason) =>
            EndReason == reason && _queuedState == null && IsInState(nameof(GameState.Finishing));

        private bool IsInState(string name) => _flow?.GetCurrentStateInfo(0)?.data.name == name;

        private void SwitchTo(GameState state)
        {
            // SetInt synchronously calls OnExit and OnEnter in XFFSM. Drain any requests those
            // callbacks make after the current transition returns; an explicit menu exit wins.
            if (_queuedState == null || state == GameState.Menu)
                _queuedState = state;
            if (_switching)
                return;

            _switching = true;
            try
            {
                while (_queuedState is GameState next)
                {
                    _queuedState = null;
                    _flow.SetInt(StateParameter, (int)next);
                }
            }
            finally
            {
                _switching = false;
                if (IsBattleActive)
                    RefreshBattleTimeScale();
            }
        }
    }
}
