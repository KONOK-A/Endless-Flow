using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.UI.MainMenuPanel;
using Games.MainModule.UI.ToastPanel;
using UnityEngine;
using UnityEngine.SceneManagement;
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
            if (userData is not Module mainModule)
                throw new System.Exception("参数传递异常");

            _mainModule = mainModule;
            if (SceneManager.GetActiveScene().name == "Menu")
                OpenMenu();
            else
                mainModule.LoadController<SceneController>().LoadScene("Menu", OpenMenu, error =>
                {
                    Debug.LogWarning(error);
                    OpenMenu();
                    _mainModule.LoadPanel<ToastPanel>().SetView("主菜单场景加载失败。", 3f);
                });
        }

        private void OpenMenu()
        {
            _mainMenuPanel = _mainModule.LoadPanel<MainMenuPanel>();
            _mainModule.LoadController<AudioController>().PlayBGM(AduioConst.MenuBgm);
            Cursor.visible = true;
            if (SceneManager.GetActiveScene().name == "Menu")
                _mainModule.LoadController<GameController>().BeginMenu();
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
