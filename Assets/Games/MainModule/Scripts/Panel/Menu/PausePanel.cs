using System;
using Games.MainModule.Scripts.Controller;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XFGameFramework;
using Toast = Games.MainModule.UI.ToastPanel.ToastPanel;

namespace Games.MainModule.UI.PausePanel
{
    public class PausePanel : Panel
    {
        [SerializeField] private Button resumeButton;
        private Selectable _previousSelection;
        private GameController _gameController;
        private Action _retrySkillReward;
        private Toast _rewardNotice;

        internal static PausePanel TryOpen(Module module, Action retryReward = null)
        {
            PausePanel panel = null;
            try
            {
                panel = module.GetView<PausePanel>();
                if (!panel || panel._gameController == null)
                    panel = PanelLoadRecovery.TryOpen<PausePanel>(module);
                if (panel && retryReward != null)
                    panel.ShowSkillRewardRetry(retryReward);
                return panel;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                PanelLoadRecovery.Discard(panel);
                return null;
            }
        }

        private void ShowSkillRewardRetry(Action retry)
        {
            _retrySkillReward = retry;
            _rewardNotice = Module.LoadPanel<Toast>(UIType.UI, transform);
            if (!_rewardNotice)
                throw new InvalidOperationException("奖励重试提示加载失败。");
            _rewardNotice.SetPersistentMessage("奖励加载失败：选「继续」重试，返回菜单不存档");
        }

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            if (!isActiveAndEnabled || !resumeButton || !resumeButton.IsActive() || !resumeButton.IsInteractable())
                throw new InvalidOperationException("暂停界面缺少可用的继续按钮。");
            _gameController = Module.LoadController<GameController>();
            _gameController.SetPaused(this, true);
            var selected = EventSystem.current?.currentSelectedGameObject;
            _previousSelection = selected ? selected.GetComponent<Selectable>() : null;
            resumeButton.Select();
        }

        private void LateUpdate()
        {
            var events = EventSystem.current;
            if (!events) return;
            var selected = events.currentSelectedGameObject;
            if (selected && selected.activeInHierarchy && selected.transform.IsChildOf(transform))
                return;
            if (IsTop() && !PanelManager.GetTopPanel(UIType.DontDestroyUI))
                resumeButton.Select();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            transform.SetAsLastSibling();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (_retrySkillReward != null)
                PanelLoadRecovery.Discard(_rewardNotice ? _rewardNotice : GetComponentInChildren<Toast>(true));
            _retrySkillReward = null;
            _rewardNotice = null;
            _gameController?.SetPaused(this, false);
            _gameController = null;
            var selected = EventSystem.current?.currentSelectedGameObject;
            if ((!selected || selected.transform.IsChildOf(transform)) && _previousSelection &&
                _previousSelection.IsActive() && _previousSelection.IsInteractable())
                _previousSelection.Select();
            _previousSelection = null;
            transform.SetAsFirstSibling();
        }

        public void OnBtnBackClick()
        {
            var retry = _retrySkillReward;
            Close();
            retry?.Invoke();
        }
        public void OnBtnMenuClick()
        {
            if (isActiveAndEnabled)
                _gameController?.ReturnToMenu();
        }

        public void OnBtnSettingClick()
        {
            SettingPanel.SettingPanel.Show(Module);
        }
        
    }
}
