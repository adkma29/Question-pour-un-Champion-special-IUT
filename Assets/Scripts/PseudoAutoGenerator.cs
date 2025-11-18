using UnityEngine;
using TMPro;

public class PseudoAutoGenerator : MonoBehaviour
{
    [Header("Références Nécessaires")]
    public GestionnaireQuestions gestionnaireQuestions;
    
    [Header("Textes à mettre à jour")]
    public TMP_Text textePseudo;
    public TMP_Text texteIdParticipant;
    
    [Header("Configuration")]
    public float dureeAffichage = 3f;
    
    // Faune de Nouvelle-Calédonie
    private string[] animaux = {
        "Cagou", "Notou", "Roussette", "Dugong", "Tricot", "Baleine",
        "Tortue", "Requin", "Raie", "Gecko", "Scinque", "Perruche",
        "Pigeon", "Corbeau", "Salangane", "Noddi", "Heron", "Aigrette",
        "Crabe", "Bernard", "Nautile", "Poulpe", "Seiche", "Murene",
        "Poisson", "Labre", "Perroquet", "Papillon", "Cigale", "Mante"
    };
    
    // Flore de Nouvelle-Calédonie
    private string[] plantes = {
        "Niaouli", "Kaori", "Banian", "Cocotier", "Pandanus", "Araucaria",
        "Fougere", "Orchidee", "Hibiscus", "Bougainvillier", "Flamboyant", "Tulipier",
        "Palmier", "Bambou", "Mangrove", "Paletuviers", "Santal", "Gaiac",
        "Acacia", "Mimosa", "Lantana", "Alamanda", "Frangipanier", "Jasmin",
        "Niaoulis", "Badamier", "Manguier", "Goyavier", "Papayer", "Bananier"
    };
    
    void Start()
    {
        Debug.Log("═════════════════════════════════════════");
        Debug.Log("🌴 GÉNÉRATEUR DE PSEUDO NC - DÉMARRAGE 🌴");
        Debug.Log("═════════════════════════════════════════");
        
        // NE PAS générer au Start, attendre l'appel depuis GestionnaireQuestions
        // GenererEtValiderPseudo();
    }
    
    public void GenererEtValiderPseudo()
    {
        // Combine aléatoirement les listes
        string[] tousLesMots = new string[animaux.Length + plantes.Length];
        animaux.CopyTo(tousLesMots, 0);
        plantes.CopyTo(tousLesMots, animaux.Length);
        
        // Sélectionne un mot aléatoire
        string motNC = tousLesMots[Random.Range(0, tousLesMots.Length)];
        
        // Ajoute un chiffre entre 1 et 99
        int numero = Random.Range(1, 100);
        
        string pseudoGenere = $"{motNC}{numero}";
        
        // Génère un ID participant SÉQUENTIEL : 0001, 0002, 0003...
        int dernierID = PlayerPrefs.GetInt("DernierIDParticipant", 0);
        int idParticipant = dernierID + 1;
        
        // Sauvegarde le nouveau dernier ID
        PlayerPrefs.SetInt("DernierIDParticipant", idParticipant);
        
        Debug.Log($"🎲 PSEUDO GÉNÉRÉ : {pseudoGenere}");
        Debug.Log($"🎟️ ID PARTICIPANT : {idParticipant:D4}");
        
        // Sauvegarde dans PlayerPrefs
        PlayerPrefs.SetString("PseudoJoueur", pseudoGenere);
        PlayerPrefs.SetInt("IDParticipant", idParticipant);
        PlayerPrefs.Save();
        
        Debug.Log("✅ Données sauvegardées dans PlayerPrefs");
        
        // Met à jour les textes du panel
        if (textePseudo != null)
        {
            textePseudo.text = $"<size=18>Ton pseudo est...</size>\n\n<size=30><b><color=yellow>{pseudoGenere}</color></b></size>";
        }
        else
        {
            Debug.LogWarning("⚠️ textePseudo non assigné !");
        }
        
        if (texteIdParticipant != null)
        {
            texteIdParticipant.text = $"<size=18>N° de participant</size>\n\n<size=30><color=yellow>{idParticipant:D4}</color></b></size>";
        }
        else
        {
            Debug.LogWarning("⚠️ texteIdParticipant non assigné !");
        }
        
        // Attend X secondes puis lance le quiz
        Invoke("LancerQuizApresAffichage", dureeAffichage);
    }
    
    private void LancerQuizApresAffichage()
    {
        if (gestionnaireQuestions != null)
        {
            Debug.Log("🚀 Lancement du quiz...");
            gestionnaireQuestions.LancerChargementEtQuiz();
        }
        else
        {
            Debug.LogError("❌ ERREUR : GestionnaireQuestions non assigné !");
        }
    }
}
