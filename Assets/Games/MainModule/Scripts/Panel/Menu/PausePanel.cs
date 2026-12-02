using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using XFGameFramework;

namespace Games.MainModule.UI.PausePanel
{
    public class PausePanel : Panel
    {
        private GameController _gameController;

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            _gameController = Module.LoadController<GameController>();
            _gameController.SetPaused(this, true);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            transform.SetAsLastSibling();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _gameController?.SetPaused(this, false);
            _gameController = null;
            transform.SetAsFirstSibling();
        }

        public void OnBtnBackClick()
        {
            Close();
        }
        public void OnBtnMenuClick()
        {
            Module.LoadController<GameController>().SetGameState(GameState.Start);
            Close();
        }

        public void OnBtnSettingClick()
        {
            SettingPanel.SettingPanel.Show(Module);
        }
        
    }
}
