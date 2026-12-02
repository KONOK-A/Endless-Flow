using UnityEngine;
using UnityEngine.EventSystems;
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
        private Button _closeButton;
        private GameObject _previousSelection;

        private AudioController AudioController => Module.LoadController<AudioController>();

        internal static void Show(Module module)
        {
            if (module.GetView<SettingPanel>() != null)
                return;

            var eventSystem = EventSystem.current;
            var previousSelection = eventSystem != null ? eventSystem.currentSelectedGameObject : null;
            var panel = module.LoadPanel<SettingPanel>();
            if (panel == null)
                return;

            panel._previousSelection = previousSelection;
            panel._closeButton.Select();
        }

        protected override void Awake()
        {
            base.Awake();
            _closeButton = GetComponentInChildren<Button>(true);
            SetNavigation(_closeButton, down: sfxToggle, left: bgmToggle);
            SetNavigation(bgmToggle, up: _closeButton, down: bgmSlider, right: sfxToggle);
            SetNavigation(sfxToggle, up: _closeButton, down: bgmSlider, left: bgmToggle);
            SetNavigation(bgmSlider, up: bgmToggle, down: sfxSlider);
            SetNavigation(sfxSlider, up: bgmSlider);
        }

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            bgmSlider.SetValueWithoutNotify(AudioController.GetBGMVolume());
            sfxSlider.SetValueWithoutNotify(AudioController.GetSFXVolume());
            bgmToggle.SetIsOnWithoutNotify(!AudioController.GetMute(AudioType.BGM));
            sfxToggle.SetIsOnWithoutNotify(!AudioController.GetMute(AudioType.Sound));
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            transform.SetAsLastSibling();
        }

        protected override void OnDisable()
        {
            var eventSystem = EventSystem.current;
            if (eventSystem != null)
            {
                var selection = eventSystem.currentSelectedGameObject;
                if (selection == null || selection.transform.IsChildOf(transform))
                {
                    var previous = _previousSelection != null ? _previousSelection.GetComponent<Selectable>() : null;
                    if (previous != null && previous.IsActive() && previous.IsInteractable())
                        previous.Select();
                    else
                        eventSystem.SetSelectedGameObject(null);
                }
            }

            _previousSelection = null;
            transform.SetAsFirstSibling();
            base.OnDisable();
        }

        private void LateUpdate()
        {
            if (!IsTop() || PanelManager.GetTopPanel(UIType.DontDestroyUI) != null)
                return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                OnBtnCloseClick();
                return;
            }

            var eventSystem = EventSystem.current;
            if (eventSystem == null)
                return;

            var selection = eventSystem.currentSelectedGameObject;
            if (selection == null || !selection.transform.IsChildOf(transform))
                _closeButton.Select();
        }

        private static void SetNavigation(Selectable control, Selectable up = null, Selectable down = null,
            Selectable left = null, Selectable right = null)
        {
            control.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = up,
                selectOnDown = down,
                selectOnLeft = left,
                selectOnRight = right
            };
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
