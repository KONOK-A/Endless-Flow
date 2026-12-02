using System.Collections.Generic;
using Games.MainModule.Scripts.Model;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFABManager;
using XFFSM;
using XFGameFramework;

namespace Games.MainModule.Scripts.Controller
{
    public class GameController : XFGameFramework.Controller
    {
        private enum BattlePhase
        {
            Inactive,
            Menu,
            Playing,
            EndingWithAnchor,
            ClaimingVictoryRewards
        }

        private BattlePhase _battlePhase;
        private Timer _anchorEndTimer;
        private readonly HashSet<object> _pauseOwners = new();
        private bool _slowMotion;
        internal bool IsBattleActive => _battlePhase == BattlePhase.Playing;
        internal bool CanOperateBattle => IsBattleActive && _pauseOwners.Count == 0;
        internal bool CanClaimSkillReward => IsBattleActive || _battlePhase == BattlePhase.ClaimingVictoryRewards;
        internal BattleEndReason EndReason { get; private set; }
        internal bool ResultSaveFailed { get; private set; }
        internal string MenuError { get; set; }

        public int ReleaseMagicCount => GetGameModel().releaseMagicCount;
        public int KillEnemyCount => GetGameModel().killEnemyCount;
        public int TransCount => GetGameModel().transCount;
        public bool IsFirst => GetGameModel().isFirst;
        
        public bool IsContinue
        {
            get => GetGameModel().isContinue;
            set => GetGameModel().isContinue = value;
        }
        private GameModel GetGameModel()
        {
            GameModel model = Module.GetModel<GameModel>();
            if (model == null)
            {
                model = new GameModel()
                {
                    transCount = 0,
                    killEnemyCount = 0,
                    releaseMagicCount = 0
                };
                Module.AddModel(model);
            }
            
            return model;
        }

        public void InitGameModel()
        {
            var model = GetGameModel();
            model.InitGameModel();
            EndReason = BattleEndReason.None;
            ResultSaveFailed = false;
        }

        internal void BeginBattle()
        {
            _battlePhase = BattlePhase.Playing;
            UpdateTimeScale();
        }

        internal void BeginMenu()
        {
            _battlePhase = BattlePhase.Menu;
            UpdateTimeScale();
        }

        internal void SetPaused(object owner, bool paused)
        {
            if (paused)
                _pauseOwners.Add(owner);
            else
                _pauseOwners.Remove(owner);
            UpdateTimeScale();
        }

        internal void SetBattleSlowMotion(bool slow)
        {
            _slowMotion = slow && CanOperateBattle;
            UpdateTimeScale();
        }

        private void UpdateTimeScale()
        {
            Time.timeScale = _battlePhase == BattlePhase.Menu || CanOperateBattle
                ? (_slowMotion ? 0.1f : 1f)
                : 0f;
        }

        internal void BeginAnchorEnd()
        {
            _battlePhase = BattlePhase.EndingWithAnchor;
            UpdateTimeScale();
            _anchorEndTimer = TimerManager.DelayInvoke(CompleteAnchorEnd, 1.5f, ignoreTimeScale: true);
        }

        private void CompleteAnchorEnd()
        {
            if (_battlePhase == BattlePhase.EndingWithAnchor)
                EndBattle(BattleEndReason.Anchor);
        }

        internal void FinishBattle()
        {
            if (!IsBattleActive)
                return;

            _battlePhase = BattlePhase.ClaimingVictoryRewards;
            UpdateTimeScale();
            CompleteVictory();
        }

        internal void CompleteVictory()
        {
            if (_battlePhase != BattlePhase.ClaimingVictoryRewards || Module.LoadController<TowerController>().HasSkillRewards)
                return;

            EndReason = BattleEndReason.Victory;
            RetryResultSave();
            EndBattle(BattleEndReason.Victory);
        }

        internal void Defeat()
        {
            if (IsBattleActive)
                EndBattle(BattleEndReason.Defeat);
        }

        internal void RetryResultSave()
        {
            if (EndReason == BattleEndReason.Victory)
                ResultSaveFailed = !Module.LoadController<SaveLoadController>().TrySaveMagicArchive();
        }

        private void EndBattle(BattleEndReason reason)
        {
            EndReason = reason;
            SetGameState(GameState.GameEnd);
        }

        public void AddReleaseMagicCount()
        {
            GetGameModel().releaseMagicCount += 1;
        }

        public void AddTransCount(int count)
        {
            GetGameModel().transCount += count;
        }

        public void AddKillEnemyCount()
        {
            if (IsBattleActive)
                GetGameModel().killEnemyCount += 1;
        }

        public void SetGameState(GameState gameState)
        {
            _anchorEndTimer?.Abort();
            _anchorEndTimer = null;
            _battlePhase = BattlePhase.Inactive;
            _pauseOwners.Clear();
            _slowMotion = false;
            UpdateTimeScale();
            GetGameModel().gameState = gameState;
            //装态机的状态修改,并负责启动状态机
            var fsm = FSMController.GetFSM("GameState");
            if (fsm == null)
            {
                RuntimeFSMController RunFsm =
                    AssetBundleManager.LoadAsset<RuntimeFSMController>(Module.ProjectName, "GameState");
                fsm = FSMController.StartupFSM("GameState", RunFsm, Module);
            }

            fsm.SetInt("State", (int)gameState);
        }

        public void SetFirstState(bool b)
        {
            GetGameModel().isFirst = b;
        }


    }

}
