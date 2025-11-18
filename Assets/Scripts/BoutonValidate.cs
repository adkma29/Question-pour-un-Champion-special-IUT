using UnityEngine;
using UnityEngine.UI;

public class BoutonValidate : MonoBehaviour
{
    public GestionnaireJoueur gestionnaireJoueur;
    
    void Awake()
    {
        Debug.LogError("═════════════════════════════════════════");
        Debug.LogError("BOUTON VALIDATE - AWAKE");
        Debug.LogError("GameObject: " + gameObject.name);
        Debug.LogError("GestionnaireJoueur assigné: " + (gestionnaireJoueur != null));
        Debug.LogError("═════════════════════════════════════════");
    }
    
    void Start()
    {
        Debug.LogError("BOUTON VALIDATE - START");
        
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            Debug.LogError("✅ Bouton component trouvé");
            Debug.LogError("   Interactable: " + btn.interactable);
            Debug.LogError("   Listeners existants: " + btn.onClick.GetPersistentEventCount());
            btn.onClick.AddListener(OnButtonClick);
            Debug.LogError("✅ Listener OnButtonClick ajouté");
        }
        else
        {
            Debug.LogError("❌ PAS DE BUTTON COMPONENT !");
        }
    }
    
    void OnButtonClick()
    {
        Debug.LogError("🎯🎯🎯 BOUTON CLIQUÉ 🎯🎯🎯");
        
        if (gestionnaireJoueur != null)
        {
            Debug.LogError("✅ Appel de ValiderPseudo()");
            gestionnaireJoueur.ValiderPseudo();
        }
        else
        {
            Debug.LogError("❌ GestionnaireJoueur NON ASSIGNÉ !");
        }
    }
}
