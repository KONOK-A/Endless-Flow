using Games.MainModule.Scripts.Const;
using UnityEngine;
using UnityEngine.UI;

public class EleItem : MonoBehaviour
{
    
    public Image icon;
    public Text value;
    
    public void UpdateView(Sprite sprite, string text,ElementType elementType)
    {
        icon.sprite = sprite;
        value.text = text;
        value.color = ColorConst.ElementColors[elementType];
    }
}
