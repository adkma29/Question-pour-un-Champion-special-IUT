using UnityEngine;
using TMPro;
using System.Collections;

public class AfficheurPseudoGenere : MonoBehaviour
{
    [Header("Configuration")]
    [Tooltip("TextMeshPro pour afficher le pseudo généré")]
    public TMP_Text textePseudo;
    
    [Tooltip("TextMeshPro pour afficher l'ID participant")]
    public TMP_Text texteIdParticipant;
    
    [Tooltip("Durée d'affichage en secondes")]
    public float dureeAffichage = 3f;
    
    void Start()
    {
        Debug.LogError("🖥️ [AfficheurPseudoGenere] START - Vérification des références...");
        
        if (textePseudo == null)
            Debug.LogError("❌ [AfficheurPseudoGenere] TextePseudo NON assigné !");
        
        if (texteIdParticipant == null)
            Debug.LogError("❌ [AfficheurPseudoGenere] TexteIdParticipant NON assigné !");
    }
    
    /// <summary>
    /// Affiche le pseudo et l'ID générés (le panel est déjà visible grâce à la transition)
    /// </summary>
    public void AfficherPseudoGenere(string pseudo, int idParticipant)
    {
        Debug.LogError($"🎯 [AfficheurPseudoGenere] AfficherPseudoGenere(\"{pseudo}\", {idParticipant})");
        
        // Met à jour les textes
        if (textePseudo != null)
        {
            textePseudo.text = $"Votre pseudo : <color=yellow>{pseudo}</color>";
            Debug.LogError($"✅ [AfficheurPseudoGenere] Texte pseudo défini : {textePseudo.text}");
        }
        else
        {
            Debug.LogError("❌ [AfficheurPseudoGenere] textePseudo NULL !");
        }
        
        if (texteIdParticipant != null)
        {
            texteIdParticipant.text = $"ID Participant : <color=cyan>{idParticipant}</color>\n\n<size=18>Notez votre ID pour le tirage au sort !</size>";
            Debug.LogError($"✅ [AfficheurPseudoGenere] Texte ID défini : {texteIdParticipant.text}");
        }
        else
        {
            Debug.LogError("❌ [AfficheurPseudoGenere] texteIdParticipant NULL !");
        }
    }
}
