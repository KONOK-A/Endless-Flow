using Games.MainModule.Scripts.Const;
using Games.MainModule.UI.MainMenuPanel;
using UnityEngine;
using XFFSM;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

namespace Games.MainModule.FSM.States
{
    public class GameStart : FSMState
    {
        private MainMenuPanel _mainMenuPanel;
        private Module _mainModule;
        public override void OnEnter()
        {
            base.OnEnter();
            if (userData is Module mainModule)
            {
                _mainMenuPanel = mainModule.LoadPanel<MainMenuPanel>();
                _mainModule = mainModule;
                _mainModule.LoadController<AudioController>().PlayBGM(AduioConst.MenuBgm);
                Cursor.visible = true;
            }
            else
            {
                throw new System.Exception("参数传递异常");
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            if (_mainMenuPanel == null) return;
            //关闭起始面板
            _mainMenuPanel.Close();
            _mainMenuPanel = null;
        }
    }
}
