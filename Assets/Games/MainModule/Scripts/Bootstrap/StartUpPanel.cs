using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.MainModule.Scripts.UI
{
    public class StartUpPanel : MonoBehaviour
    {
        [SerializeField] private Slider progress_Slider;
        [SerializeField] private TextMeshProUGUI text_Tip;
        private void Start()
        {
            
            progress_Slider.gameObject.SetActive(false);
            text_Tip.text = string.Empty;
        }
        public void UpdateProgress(float progress)
        {
            progress_Slider.gameObject.SetActive(true);
            progress_Slider.value = progress;
        }
        public void ShowTip(string message)
        {
            text_Tip.SetText(message);
        }

    }
}
