using UnityEngine;
using UnityEngine.EventSystems;

public class UiClickProbe : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("UI CLICK");
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("UI HOVER");
    }
}
