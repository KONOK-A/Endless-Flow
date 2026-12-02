using System;
using Games.MainModule.Scripts.Const;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.UI.MainMenuPanel;
using Games.MainModule.UI.SettingPanel;
using Games.MainModule.UI.ToastPanel;
using UnityEngine;
using UnityEngine.SceneManagement;
using XFFSM;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;

namespace Games.MainModule.FSM.States
{
    public class MenuState : FSMState
    {
        private GameController Game => (GameController)userData;
        private MainMenuPanel _mainMenuPanel;
        private int _entry;

        public override void OnEnter()
        {
            var entry = ++_entry;
            Time.timeScale = 0f;
            if (SceneManager.GetActiveScene().name == "Menu")
            {
                OpenMenu(entry, null);
                return;
            }

            try
            {
                Game.Module.LoadController<SceneController>().LoadScene("Menu",
                    () => OpenMenu(entry, null), error => OpenMenu(entry, error));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                OpenMenu(entry, "主菜单场景加载失败。");
            }
        }

        private void OpenMenu(int entry, string error)
        {
            if (entry != _entry || !Game.FlowRunning || _mainMenuPanel)
                return;

            var module = Game.Module;
            _mainMenuPanel = PanelLoadRecovery.TryOpen<MainMenuPanel>(module);
            Cursor.visible = true;
            if (!_mainMenuPanel)
            {
                Game.RecoveryDialog.ShowTips("主菜单加载失败", "可以重新打开主菜单。",
                    () =>
                    {
                        Game.RecoveryDialog.Hide();
                        OpenMenu(entry, error);
                    }, Application.Quit, btnConfirmText: "重试", btnCancelText: "退出游戏");
                return;
            }
            if (SceneManager.GetActiveScene().name == "Menu")
                Time.timeScale = 1f;
            Game.MenuReady = true;
            try
            {
                module.LoadController<AudioController>().PlayBGM(AduioConst.MenuBgm);
            }
            catch (Exception exception)
            {
                // A playback failure must not disable a menu that has already opened.
                Debug.LogException(exception);
            }
            if (!string.IsNullOrEmpty(error))
            {
                Debug.LogWarning(error);
                module.LoadPanel<ToastPanel>()?.SetView("主菜单场景加载失败。", 3f);
            }
        }

        public override void OnExit()
        {
            _entry++;
            Game.MenuReady = false;
            if (_mainMenuPanel)
                _mainMenuPanel.Close();
            _mainMenuPanel = null;
            var settings = Game.FlowRunning ? Game.Module.GetView<SettingPanel>() : null;
            if (settings)
                settings.Close();
        }
    }
}
