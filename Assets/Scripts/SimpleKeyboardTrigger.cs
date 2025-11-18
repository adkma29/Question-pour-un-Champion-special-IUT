using UnityEngine;

public class SimpleKeyboardTrigger : MonoBehaviour
{
    public GameObject keyboardGO; // référence vers OVRVirtualKeyboard (GameObject)
    
    [Header("Validation")]
    public GestionnaireJoueur gestionnaireJoueur; // À relier dans l'inspector

    void OnEnable() { if (keyboardGO) keyboardGO.SetActive(false); } // démarre caché

    // Appelés depuis l'InputField (OnSelect / OnEndEdit)
    public void ShowKeyboard() { if (keyboardGO) keyboardGO.SetActive(true); }
    public void HideKeyboard() { if (keyboardGO) keyboardGO.SetActive(false); }
    
    // Nouvelle fonction pour valider depuis le clavier virtuel
    public void OnKeyboardValidate()
    {
        Debug.Log("[SimpleKeyboard] OnKeyboardValidate appelé");
        
        if (gestionnaireJoueur != null)
        {
            Debug.Log("[SimpleKeyboard] Appel de ValiderPseudo()");
            gestionnaireJoueur.ValiderPseudo();
            HideKeyboard();
        }
        else
        {
            Debug.LogWarning("[SimpleKeyboard] GestionnaireJoueur non assigné");
        }
    }
}
