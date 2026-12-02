using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XFGameFramework;
using Toast = Games.MainModule.UI.ToastPanel.ToastPanel;

namespace Games.MainModule.UI.MainMenuPanel
{
    public class MainMenuPanel : Panel
    {
        public Button continueButton;
        [SerializeField] private Button newGameButton;
        private GameController GameController => Module.LoadController<GameController>();

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            var archive = Module.LoadController<SaveLoadController>().LoadCurrentArchive(out var archiveError);
            if (continueButton != null)
                continueButton.gameObject.SetActive(archive != null);
            (archive != null && continueButton ? continueButton : newGameButton).Select();

            var error = GameController.MenuError ?? archiveError;
            GameController.MenuError = null;
            if (!string.IsNullOrEmpty(error))
                TimerManager.DelayFrame(gameObject, () => Module.LoadPanel<Toast>().SetView(error, 4f));
        }

        private void LateUpdate()
        {
            var events = EventSystem.current;
            if (!events) return;
            var selection = events.currentSelectedGameObject;
            if ((!selection || !selection.activeInHierarchy) && IsTop() && !PanelManager.GetTopPanel(UIType.DontDestroyUI))
                (continueButton && continueButton.isActiveAndEnabled ? continueButton : newGameButton).Select();
        }

        #region UI事件监听

        public void OnBtnNewGameClick()
        {
            GameController.IsContinue = false;
            GameController.SetGameState(GameState.Game);
        }

        public void OnBtnContinueClick()
        {
            if (Module.LoadController<SaveLoadController>().LoadCurrentArchive(out var error) == null)
            {
                continueButton.gameObject.SetActive(false);
                newGameButton.Select();
                Module.LoadPanel<Toast>().SetView(error ?? "没有可继续的存档。", 3f);
                return;
            }

            GameController.IsContinue = true;
            GameController.SetGameState(GameState.Game);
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
