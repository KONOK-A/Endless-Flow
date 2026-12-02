using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Games.MainModule.Scripts.UI
{
    public class TipPanel : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI Title;
        [SerializeField]
        private TextMeshProUGUI Content;
        [SerializeField]
        private TextMeshProUGUI Btn_Confirm_Text;
        [SerializeField]
        private TextMeshProUGUI Btn_Cancel_Text;
        [SerializeField]
        private Button Btn_Confirm;
        [SerializeField]
        private Button Btn_Cancel;

        public void ShowTips(string Title, string Content, UnityAction onConfirm = null, UnityAction onCancel = null,
            bool isShowCancel = true, string btnConfirmText = "确定", string btnCancelText = "取消")
        {
            this.Title.text = Title;
            this.Content.text = Content;
            Btn_Confirm.onClick.RemoveAllListeners();
            Btn_Cancel.onClick.RemoveAllListeners();
            if (onConfirm != null)
            {
                Btn_Confirm.onClick.AddListener(onConfirm);
            }
            if (onCancel != null)
            {
                Btn_Cancel.onClick.AddListener(onCancel);
            }
            Btn_Confirm_Text.text = btnConfirmText;
            Btn_Cancel_Text.text = btnCancelText;

            Btn_Confirm.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnRight = isShowCancel ? Btn_Cancel : null
            };
            Btn_Cancel.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnLeft = Btn_Confirm
            };
            Btn_Cancel.gameObject.SetActive(isShowCancel);
            gameObject.SetActive(true);
            Btn_Confirm.Select();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            Btn_Confirm.onClick.RemoveAllListeners();
            Btn_Cancel.onClick.RemoveAllListeners();
        }

        private void LateUpdate()
        {
            var events = EventSystem.current;
            if (!events) return;
            var selection = events.currentSelectedGameObject;
            if (!selection || !selection.activeInHierarchy || !selection.transform.IsChildOf(transform))
                Btn_Confirm.Select();
        }
    }
}
