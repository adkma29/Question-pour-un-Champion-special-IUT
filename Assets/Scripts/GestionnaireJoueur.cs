using UnityEngine;
using TMPro;

public class GestionnaireJoueur : MonoBehaviour
{
    [Header("Panneaux à Gérer")]
    [SerializeField] GameObject panelCreationPseudo;
    [SerializeField] GameObject panelInfoParticipant;

    [Header("Éléments d'Interface")]
    [SerializeField] TMP_InputField champSaisiePseudo;   // champ TMP
    [SerializeField] TextMeshProUGUI textePseudoInfo;     // "Pseudo : ..."
    [SerializeField] TextMeshProUGUI texteIdParticipant;  // "N° de participant : 0001"

    [Header("Dépendances")]
    [SerializeField] GestionnaireQuestions gestionnaireQuestions;

    void Awake()
    {
        Debug.LogError("═════════════════════════════════════════");
        Debug.LogError("GESTIONNAIRE JOUEUR - AWAKE APPELÉ");
        Debug.LogError("GameObject: " + gameObject.name);
        Debug.LogError("═════════════════════════════════════════");
        
        if (champSaisiePseudo != null)
        {
            Debug.LogError("✅ champSaisiePseudo assigné");
            champSaisiePseudo.onEndEdit.AddListener(OnEndEditHandler);
        }
        else
        {
            Debug.LogError("❌ champSaisiePseudo NULL");
        }
    }
    
    void Start()
    {
        Debug.LogError("═════════════════════════════════════════");
        Debug.LogError("GESTIONNAIRE JOUEUR - START APPELÉ");
        Debug.LogError("═════════════════════════════════════════");
    }

    void OnDestroy()
    {
        if (champSaisiePseudo != null)
            champSaisiePseudo.onEndEdit.RemoveListener(OnEndEditHandler);
    }

    void OnEndEditHandler(string value)
    {
        Debug.Log($"[GestionnaireJoueur] onEndEdit → '{value}'");
        TryValidate(value);
    }

    // Bouton "Valider" (UI) ou appel direct
    public void ValiderPseudo()
    {
        Debug.LogError("🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥");
        Debug.LogError("VALIDER PSEUDO APPELÉ !!!");
        Debug.LogError("🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥🔥");
        
        string value = champSaisiePseudo != null ? champSaisiePseudo.text : null;
        Debug.LogError("[GestionnaireJoueur] Texte récupéré: " + value);
        TryValidate(value);
    }

    // Hook à relier au bouton "Valider/Enter" du clavier système (si tu veux by-pass le bouton UI)
    public void SubmitFromKeyboard()
    {
        Debug.Log("[GestionnaireJoueur] SubmitFromKeyboard() appelé.");
        ValiderPseudo();
    }

    void TryValidate(string value)
    {
        if (champSaisiePseudo == null)
        {
            Debug.LogError("[GestionnaireJoueur] champSaisiePseudo NULL → abandon.");
            return;
        }
        if (panelCreationPseudo == null || panelInfoParticipant == null ||
            textePseudoInfo == null || texteIdParticipant == null || gestionnaireQuestions == null)
        {
            Debug.LogError("[GestionnaireJoueur] Références UI/Dépendances manquantes dans l’Inspector.");
            return;
        }

        string pseudo = (value ?? string.Empty).Trim();
        Debug.Log($"[GestionnaireJoueur] Pseudo récupéré: '{pseudo}' (len={pseudo.Length})");

        if (pseudo.Length == 0)
        {
            Debug.LogWarning("[GestionnaireJoueur] Pseudo vide → pas de transition.");
            return;
        }

        // ----- ID incrémental -----
        int dernierId = PlayerPrefs.GetInt("DernierIDParticipant", 0);
        int nouvelId = dernierId + 1;
        PlayerPrefs.SetInt("DernierIDParticipant", nouvelId);
        PlayerPrefs.SetString("PseudoJoueur", pseudo);
        PlayerPrefs.SetInt("IDParticipant", nouvelId);
        PlayerPrefs.Save();
        string idFormatte = nouvelId.ToString("D4");

        // ----- MAJ UI -----
        textePseudoInfo.text = "Pseudo : " + pseudo;
        texteIdParticipant.text = "N° de participant : " + idFormatte;

        // ----- Switch de panneaux -----
        panelCreationPseudo.SetActive(false);
        panelInfoParticipant.SetActive(true);

        Debug.Log("[GestionnaireJoueur] Transition vers panelInfoParticipant OK.");
    }

    // Bouton "Commencer le Quiz !" (écran suivant)
    public void LancerLeQuiz()
    {
        if (panelInfoParticipant != null) panelInfoParticipant.SetActive(false);
        if (gestionnaireQuestions != null) gestionnaireQuestions.LancerChargementEtQuiz();
        else Debug.LogError("[GestionnaireJoueur] gestionnaireQuestions manquant.");
    }
}
