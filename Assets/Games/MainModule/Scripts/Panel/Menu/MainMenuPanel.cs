using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;

namespace Games.MainModule.UI.MainMenuPanel
{
    public class MainMenuPanel : Panel
    {
        public Button continueButton;
        private GameController GameController => Module.LoadController<GameController>();

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            if (continueButton != null)
                continueButton.gameObject.SetActive(Module.LoadController<SaveLoadController>().LoadCurrentArchive() != null);
        }

        #region UI事件监听

        public void OnBtnNewGameClick()
        {
            Module.LoadController<SaveLoadController>().DeleteArchive();
            GameController.IsContinue = false;
            //进入下一个游戏状态
            GameController.SetGameState(GameState.Game);
            //关闭界面
            Close();
        }

        public void OnBtnContinueClick()
        {
            GameController.IsContinue = true;
            GameController.SetGameState(GameState.Game);
            //关闭页面
            Close();
        }

        public void OnBtnSettingClick()
        {
            Module.LoadPanel<SettingPanel.SettingPanel>();
        }

        public void OnBtnExitClick()
        {
            Application.Quit();
        }
        #endregion
    }
}
