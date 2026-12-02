using System;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFFSM;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

namespace Games.MainModule.FSM.States
{
    public class PlayingState : FSMState
    {
        private GameController Game => (GameController)userData;
        private EnemyGenerator _enemyGenerator;

        public override void OnEnter()
        {
            var module = Game.Module;
            try
            {
                if (Game.LeavingForMenu)
                    return;

                _enemyGenerator = module.LoadView<EnemyGenerator>();
                if (!_enemyGenerator)
                    throw new InvalidOperationException("敌人生成器加载失败。");

                _enemyGenerator.Position2D(Vector2.zero);
                if (Game.LeavingForMenu)
                    return;
                if (Game.IsFirst)
                {
                    if (!module.LoadPanel<TeachPanel>())
                        throw new InvalidOperationException("教程界面加载失败。");
                    if (Game.LeavingForMenu)
                        return;
                    Game.SetFirstState(false);
                }

                module.LoadController<AudioController>().PlayBGM(AduioConst.GameBgm);
                _enemyGenerator.Setup();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Game.ReturnToMenu("Game 场景初始化失败。");
            }
        }

        public override void OnExit()
        {
            var generator = _enemyGenerator;
            _enemyGenerator = null;
            if (!Game.FlowRunning)
                return;

            Time.timeScale = 0f;
            if (!generator)
                generator = Game.Module.GetView<EnemyGenerator>();
            if (generator)
            {
                generator.Pause();
                generator.Close();
            }

            if (nextState == nameof(GameState.Finishing))
                return;

            BattleScene.ClearRewardsAndPauses(Game);
            if (nextState != nameof(GameState.Result))
                BattleScene.Close(Game.Module);
        }
    }
}
