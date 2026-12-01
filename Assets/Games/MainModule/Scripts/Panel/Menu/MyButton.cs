using UnityEngine;
using UnityEngine.EventSystems;

public class MyButton : MonoBehaviour, IPointerEnterHandler,IPointerExitHandler
{
    public float offsetY = -56f;
    public Transform downLine;
    public void OnPointerEnter(PointerEventData eventData)
    {
        downLine.gameObject.SetActive(true);
        downLine.transform.position = transform.position + new Vector3(0, offsetY, 0);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        downLine.gameObject.SetActive(false);
    }
}
