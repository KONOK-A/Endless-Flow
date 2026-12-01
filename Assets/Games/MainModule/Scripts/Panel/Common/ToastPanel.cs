using UnityEngine;
using UnityEngine.UI;
using XFGameFramework;

namespace Games.MainModule.UI.ToastPanel
{
    public class ToastPanel : Panel
    {
        [SerializeField]
        private Text content;
        private readonly Timer _closeTimer = new();

        public override void OnLoaded(params object[] param)
        {
            base.OnLoaded(param);
            transform.GetChild(0).GetComponent<RectTransform>().anchoredPosition =  new Vector3(350, 0, 0);
        }
        public void SetView(string text, float time = 1f)
        {
            content.text = text;
            TimerManager.DelayInvokeNonAlloc(_closeTimer, gameObject, Close, time, ignoreTimeScale: true);
        }
    }
}
