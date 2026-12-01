using UnityEngine.UI;
using XFGameFramework;

public class Description : Panel
{
    public Text textUI;
    public void SetText(string text)
    {
        textUI.text = text;
    }
}
