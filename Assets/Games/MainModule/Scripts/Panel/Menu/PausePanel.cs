using System;
using Games.MainModule.Scripts.Controller;
using Games.MainModule.Scripts.Utility;
using UnityEngine;
using XFGameFramework;

namespace Games.MainModule.UI.PausePanel
{
    public class PausePanel : Panel
    {
        protected override void OnEnable()
        {
            base.OnEnable();
            Time.timeScale = 0;
            transform.SetAsLastSibling();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Time.timeScale = 1;
            transform.SetAsFirstSibling();
        }

        private void Update()
        {
            Time.timeScale = 0;
        }

        public void OnBtnBackClick()
        {
            Close();
        }
        public void OnBtnMenuClick()
        {
            Close();
            Module.LoadController<GameController>().SetGameState(GameState.Start);
        }

        public void OnBtnSettingClick()
        {
            Module.LoadPanel<SettingPanel.SettingPanel>();
        }
        
    }
}