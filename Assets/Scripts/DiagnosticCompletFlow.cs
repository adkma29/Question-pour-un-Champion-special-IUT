using UnityEngine;

public class DiagnosticCompletFlow : MonoBehaviour
{
    void Start()
    {
        // AUTO-START DÉSACTIVÉ - Attente du clic manuel sur le bouton "Jouer"
        
        // Lance le diagnostic 10 secondes après le démarrage
        Invoke("LancerDiagnostic", 10f);
    }
    
    void LancerDiagnostic()
    {
        Debug.LogError("═══════════════════════════════════════════════════════");
        Debug.LogError("🔍 DIAGNOSTIC COMPLET DU FLOW");
        Debug.LogError("═══════════════════════════════════════════════════════");
        
        GestionnaireQuestions gest = FindObjectOfType<GestionnaireQuestions>();
        
        if (gest != null)
        {
            // Vérifier l'état des CanvasGroup
            var panelAccueil = gest.GetType().GetField("panelEcranAccueil", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(gest) as CanvasGroup;
            var panelPseudo = gest.GetType().GetField("panelCreationPseudo", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(gest) as CanvasGroup;
            var panelJeu = gest.GetType().GetField("panelEcranJeu", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(gest) as CanvasGroup;
            
            Debug.LogError($"📊 État des panels :");
            Debug.LogError($"   Panel Accueil alpha: {panelAccueil?.alpha}");
            Debug.LogError($"   Panel Pseudo alpha: {panelPseudo?.alpha}");
            Debug.LogError($"   Panel Jeu alpha: {panelJeu?.alpha}");
            
            // Vérifier les questions
            var questionsDuQuiz = gest.GetType().GetField("questionsDuQuiz", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(gest) as System.Collections.Generic.List<Question>;
            
            if (questionsDuQuiz != null && questionsDuQuiz.Count > 0)
            {
                Debug.LogError($"✅ Questions chargées : {questionsDuQuiz.Count}");
            }
            else
            {
                Debug.LogError($"❌ Aucune question chargée ! L'API n'a pas répondu !");
            }
            
            // Vérifier APIManager
            var apiManager = gest.GetType().GetField("apiManager", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance).GetValue(gest) as APIManager;
            
            if (apiManager != null)
            {
                Debug.LogError($"✅ APIManager assigné");
                Debug.LogError($"   URL: {apiManager.apiUrl}");
                
                if (apiManager.loadedQuestions != null && apiManager.loadedQuestions.Count > 0)
                {
                    Debug.LogError($"✅ APIManager a {apiManager.loadedQuestions.Count} questions");
                }
                else
                {
                    Debug.LogError($"❌ APIManager n'a pas de questions !");
                }
            }
            else
            {
                Debug.LogError($"❌ APIManager NON assigné !");
            }
        }
        
        Debug.LogError("═══════════════════════════════════════════════════════");
    }
}
