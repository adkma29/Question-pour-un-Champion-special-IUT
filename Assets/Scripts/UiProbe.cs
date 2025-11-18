using UnityEngine;
using UnityEngine.EventSystems;

public class UiProbe : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData e)
    {
        Debug.Log("CLICK SUR TEXTE VALIDATE");
    }
}
