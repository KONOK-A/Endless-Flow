using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;
using AudioController = Games.MainModule.Scripts.Controller.AudioController;
using AudioType = Games.MainModule.Scripts.Utility.AudioType;

namespace Games.MainModule.UI.SettingPanel
{
    public class SettingPanel : Panel
    {
        [SerializeField] private Toggle bgmToggle;
        [SerializeField] private Toggle sfxToggle;
        [SerializeField] private Slider bgmSlider;
        [SerializeField] private Slider sfxSlider;
        private AudioController AudioController => Module.LoadController<AudioController>();
        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            bgmSlider.value = AudioController.GetBGMVolume();
            sfxSlider.value = AudioController.GetSFXVolume();
            bgmToggle.isOn = !AudioController.GetMute(AudioType.BGM);
            sfxToggle.isOn = !AudioController.GetMute(AudioType.Sound);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            transform.SetAsLastSibling();
        }

        protected override void OnDisable()
        {
            transform.SetAsFirstSibling();
            base.OnDisable();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                OnBtnCloseClick();
            }
        }

        public void SetSfxVolume(float value)
        {
            AudioController.SetSFXVolume(value);
        }
        public void SetBGMVolume(float value)
        {
           AudioController.SetBGMVolume(value);
        }

        public void SetBgmMute(bool isOn)
        {
            AudioController.SetMute(AudioType.BGM,!isOn);
        }
        public void SetSfxMute(bool isOn)
        {
            AudioController.SetMute(AudioType.Sound,!isOn);
        }
        public void OnBtnCloseClick()
        {
            Close();
        }
    }
}
