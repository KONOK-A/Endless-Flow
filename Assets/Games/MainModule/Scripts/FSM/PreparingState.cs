using System;
using System.Collections;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using Games.MainModule.UI.LoadingPanel;
using UnityEngine;
using XFABManager;
using XFFSM;
using XFGameFramework;
using XFGameFramework.SkillSystem;

namespace Games.MainModule.FSM.States
{
    public class PreparingState : FSMState
    {
        private GameController Game => (GameController)userData;
        private SkillsConfig _config;
        private MagicArchive _archive;
        private int _entry;
        private bool _settled;
        private bool _buildingBattle;
        private string _error;
        private LoadingPanel _loading;
        private IEnumerator _preparation;

        public override void OnEnter()
        {
            var entry = ++_entry;
            Time.timeScale = 0f;
            // A close callback in the preceding state may already have requested Menu.
            if (Game.LeavingForMenu)
                return;
            var module = Game.Module;
            try
            {
                _config = AssetBundleManager.LoadAsset<SkillsConfig>(module.ProjectName, "SkillsConfig");
                if (_config == null)
                {
                    Settle(entry, "法术配置加载失败。");
                    return;
                }

                if (Game.StartMode != BattleStart.New)
                {
                    _archive = module.LoadController<SaveLoadController>().LoadCurrentArchive(_config, out var readError);
                    if (Game.StartMode == BattleStart.Continue && _archive == null)
                    {
                        Settle(entry, "无法继续游戏：" + (readError ?? "没有可继续的存档。"));
                        return;
                    }
                }

                if (Game.PreparationCancelled)
                {
                    Settle(entry, null);
                    return;
                }

                // One overlay owns both scene loading and resource preparation.
                _loading = PanelLoadRecovery.TryOpen<LoadingPanel>(module, UIType.DontDestroyUI);
                module.LoadController<SceneController>().LoadScene("Game",
                    () => Settle(entry, null), error => Settle(entry, error), showLoadingPanel: false);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Settle(entry, "Game 场景加载失败。");
            }
        }

        private void Settle(int entry, string error)
        {
            if (entry != _entry || !Game.FlowRunning || _settled)
                return;

            _error = error;
            _settled = true;
        }

        public override void OnUpdate()
        {
            if (!_settled)
                return;

            if (_error == null && !Game.PreparationCancelled)
            {
                try
                {
                    _preparation ??= BattleResources.Prepare(Game.Module);
                    if (_preparation.MoveNext())
                        return;
                    if (!Game.PreparationCancelled)
                        BuildBattle();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    _error = "Game 场景初始化失败。";
                }
            }
            Game.CompletePreparation(_error);
        }

        private void BuildBattle()
        {
            _buildingBattle = true;
            var module = Game.Module;
            Game.ResetBattle();
            module.LoadController<TowerController>().InitTowerModel();
            if (!SkillManager.GetConfig(_config.name))
                SkillManager.AddConfig(_config);
            module.LoadController<MagicController>().SetMagicConfig(_config);
            module.LoadController<ElementController>().InitElements(3);
            var tower = module.LoadView<MagicTower>();
            if (!tower)
                throw new InvalidOperationException("法塔加载失败。");

            tower.Position2D(new Vector2(3.8f, -0.5f));
            tower.InitializeSpells(_archive);
            if (Game.PreparationCancelled)
                return;

            var hud = module.LoadPanel<GamePanel>();
            if (!hud || !hud.isActiveAndEnabled)
                throw new InvalidOperationException("战斗界面加载失败。");
        }

        public override void OnExit()
        {
            _entry++;
            (_preparation as IDisposable)?.Dispose();
            _preparation = null;
            PanelLoadRecovery.Discard(_loading);
            _loading = null;
            if (_buildingBattle && nextState != nameof(GameState.Playing) && Game.FlowRunning)
                BattleScene.Close(Game.Module);
            _buildingBattle = false;
            _settled = false;
            _error = null;
            _config = null;
            _archive = null;
        }
    }
}
