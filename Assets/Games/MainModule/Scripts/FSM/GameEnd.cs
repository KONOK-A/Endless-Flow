using Games.MainModule.Scripts.Const;
using UnityEngine;
using XFFSM;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

namespace Games.MainModule.FSM.States
{
    public class GameEnd : FSMState
    {
        private Module _mainModule;
        public override void OnEnter()
        {
            base.OnEnter();
            if (userData is Module mainModule)
            {
                _mainModule = mainModule;
            }
            else
            {
                throw new System.Exception("参数传递异常");
            }

            Time.timeScale = 0f;
            //加载游戏场景
            InitGameScene();
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            Time.timeScale = 0f;
        }

        private void InitGameScene()
        {
            _mainModule.LoadPanel<WindUpPanel>();
        }
        public override void OnExit()
        {
            base.OnExit();
            Time.timeScale = 1f;
        }
    }
}
