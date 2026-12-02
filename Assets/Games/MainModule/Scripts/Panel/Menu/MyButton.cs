using UnityEngine;
using UnityEngine.EventSystems;

public class MyButton : MonoBehaviour, IPointerEnterHandler,IPointerExitHandler
{
    public float offsetY = -56f;
    public Transform downLine;
    private bool _hovered;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _hovered = true;
        downLine.gameObject.SetActive(true);
        downLine.transform.position = transform.position + new Vector3(0, offsetY, 0);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HideHoverLine();
    }

    private void OnDisable()
    {
        HideHoverLine();
    }

    private void HideHoverLine()
    {
        if (!_hovered)
            return;

        _hovered = false;
        if (downLine != null)
            downLine.gameObject.SetActive(false);
    }
}
