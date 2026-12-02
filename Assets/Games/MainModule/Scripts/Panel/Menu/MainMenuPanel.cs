using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;
using Toast = Games.MainModule.UI.ToastPanel.ToastPanel;

namespace Games.MainModule.UI.MainMenuPanel
{
    public class MainMenuPanel : Panel
    {
        public Button continueButton;
        private GameController GameController => Module.LoadController<GameController>();

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            var archive = Module.LoadController<SaveLoadController>().LoadCurrentArchive(out var archiveError);
            if (continueButton != null)
                continueButton.gameObject.SetActive(archive != null);

            var error = GameController.MenuError ?? archiveError;
            GameController.MenuError = null;
            if (!string.IsNullOrEmpty(error))
                TimerManager.DelayFrame(gameObject, () => Module.LoadPanel<Toast>().SetView(error, 4f));
        }

        #region UI事件监听

        public void OnBtnNewGameClick()
        {
            GameController.IsContinue = false;
            //进入下一个游戏状态
            GameController.SetGameState(GameState.Game);
            //关闭界面
            Close();
        }

        public void OnBtnContinueClick()
        {
            if (Module.LoadController<SaveLoadController>().LoadCurrentArchive(out var error) == null)
            {
                continueButton.gameObject.SetActive(false);
                Module.LoadPanel<Toast>().SetView(error ?? "没有可继续的存档。", 3f);
                return;
            }

            GameController.IsContinue = true;
            GameController.SetGameState(GameState.Game);
            //关闭页面
            Close();
        }

        public void OnBtnSettingClick()
        {
            SettingPanel.SettingPanel.Show(Module);
        }

        public void OnBtnExitClick()
        {
            Application.Quit();
        }
        #endregion
    }
}
