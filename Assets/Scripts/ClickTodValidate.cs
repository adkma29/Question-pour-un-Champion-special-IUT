using UnityEngine;
using UnityEngine.EventSystems;

public class ClickToValidate : MonoBehaviour, IPointerClickHandler
{
    public GestionnaireJoueur cible;

    public void OnPointerClick(PointerEventData e)
    {
        Debug.Log("UI CLICK reçu sur ClickableArea");
        if (cible != null) cible.ValiderPseudo();
    }
}
