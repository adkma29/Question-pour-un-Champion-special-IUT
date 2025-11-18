using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System;
using TMPro;

public class APIManager : MonoBehaviour
{
    public string apiUrl = "http://localhost/qp1c-quiz-vr/get_questions.php";

    public List<Question> loadedQuestions;

    public GestionnaireQuestions gestionnaireQuestions;
    
    // Chemin du fichier de sauvegarde local
    private string cheminFichierScores; 

    void Start()
    {
        // Définit le chemin du fichier scores.json
        cheminFichierScores = Path.Combine(Application.persistentDataPath, "scores.json");
        Debug.Log($"📁 Chemin de sauvegarde des scores : {cheminFichierScores}");
    }
    
    public void LancerChargementQuestions()
    {
        Debug.Log("📂 [APIManager] Chargement du fichier JSON local depuis Resources...");
        
        // Nom du fichier JSON dans le dossier Resources (sans l'extension .json)
        string nomFichierJson = "iut_quiz";

        // On charge le fichier texte depuis le dossier Resources
        TextAsset fichierJson = Resources.Load<TextAsset>(nomFichierJson);

        if (fichierJson == null)
        {
            Debug.LogError("❌ [APIManager] ERREUR : Impossible de charger le fichier JSON depuis Resources/" + nomFichierJson);
            Debug.LogError("Vérifie que le fichier 'iut_quiz.json' est bien dans le dossier Assets/Resources/");
            return;
        }

        string jsonResponse = fichierJson.text;
        Debug.Log("✅ [APIManager] JSON local chargé avec succès");

        // Le reste du code de parsing JSON reste identique
        string wrappedJson = "{\"questions\":" + jsonResponse + "}";
        QuestionList questionList = JsonUtility.FromJson<QuestionList>(wrappedJson);

        loadedQuestions = questionList.questions;

        Debug.Log($"✅ [APIManager] {loadedQuestions.Count} questions chargées depuis le fichier local");
        
        if (loadedQuestions.Count > 0)
        {
            Debug.Log("📝 Première question : " + loadedQuestions[0].question_text);
        }

        // Lance le quiz
        gestionnaireQuestions.StartQuiz(loadedQuestions);
    }

    // ANCIENNE MÉTHODE AVEC API PHP - DÉSORMAIS INUTILISÉE
    /*
    IEnumerator GetQuestionsRoutine()
    {
        Debug.LogError("📡 [APIManager] Envoi de la requête HTTP...");
        
        using (UnityWebRequest webRequest = UnityWebRequest.Get(apiUrl))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("❌ [APIManager] ERREUR DE CONNEXION : " + webRequest.error);
                Debug.LogError("❌ L'API ne répond pas ! Vérifie que XAMPP est lancé !");
            }
            else
            {
                Debug.LogError("✅ [APIManager] Réponse reçue de l'API");
                
                string jsonResponse = webRequest.downloadHandler.text;
                Debug.LogError("📄 [APIManager] JSON reçu : " + jsonResponse.Substring(0, Mathf.Min(200, jsonResponse.Length)) + "...");

                string wrappedJson = "{\"questions\":" + jsonResponse + "}";
                QuestionList questionList = JsonUtility.FromJson<QuestionList>(wrappedJson);

                loadedQuestions = questionList.questions;

                Debug.LogError($"✅ [APIManager] {loadedQuestions.Count} questions chargées, appel de StartQuiz()...");
                gestionnaireQuestions.StartQuiz(loadedQuestions);

                Debug.LogError("Nombre de questions chargées : " + loadedQuestions.Count);

                if (loadedQuestions.Count > 0)
                {
                    Debug.Log("Thème de la première question : " + loadedQuestions[0].question_theme);
                    Debug.Log("Texte de la première question : " + loadedQuestions[0].question_text);
                }
            }
        }
    }
    */

    //Récupérer le score par le pseudo et l'ID du participant
    public void EnvoyerScore(string pseudo, int participantId, int score)
    {
        SauvegarderScoreLocal(pseudo, participantId, score);
    }
    
    private void SauvegarderScoreLocal(string pseudo, int participantId, int score)
    {
        try
        {
            // Structure d'un score
            ScoreEntry nouveauScore = new ScoreEntry
            {
                pseudo = pseudo,
                participant_id = participantId,
                score = score,
                date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            
            // Liste des scores existants
            List<ScoreEntry> scores = new List<ScoreEntry>();
            
            // Si le fichier existe déjà, charge les scores existants
            if (File.Exists(cheminFichierScores))
            {
                string jsonExistant = File.ReadAllText(cheminFichierScores);
                ScoreList listeExistante = JsonUtility.FromJson<ScoreList>("{\"scores\":" + jsonExistant + "}");
                if (listeExistante != null && listeExistante.scores != null)
                {
                    scores = listeExistante.scores;
                }
            }
            
            // Ajoute le nouveau score
            scores.Add(nouveauScore);
            
            // Convertit en JSON
            ScoreList listeComplete = new ScoreList { scores = scores };
            string json = JsonUtility.ToJson(listeComplete, true);
            
            // Enlève les accolades de l'objet wrapper pour avoir juste le tableau
            json = json.Replace("{\"scores\":", "").TrimEnd('}');
            
            // Sauvegarde dans le fichier
            File.WriteAllText(cheminFichierScores, json);
            
            Debug.Log($"💾 Score sauvegardé localement : {pseudo} (ID: {participantId:D4}) - {score} points");
            Debug.Log($"📁 Fichier : {cheminFichierScores}");
        }
        catch (Exception e)
        {
            Debug.LogError($"❌ Erreur lors de la sauvegarde du score : {e.Message}");
        }
    }
    
    // ANCIENNE MÉTHODE API PHP - DÉSORMAIS INUTILISÉE
    /*
    private IEnumerator EnvoyerScoreRoutine(string pseudo, int participantId, int score)
    {
        // Crée un formulaire avec les données à envoyer
        WWWForm form = new WWWForm();
        form.AddField("pseudo", pseudo);
        form.AddField("participant_id", participantId.ToString());
        form.AddField("score", score);

        // URL de votre script PHP pour sauvegarder le score
        string saveScoreUrl = "http://localhost/qp1c-quiz-vr/save_score.php";

        using (UnityWebRequest webRequest = UnityWebRequest.Post(saveScoreUrl, form))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Erreur d'envoi du score : " + webRequest.error);
            }
            else
            {
                Debug.Log("Réponse du serveur : " + webRequest.downloadHandler.text);
            }
        }
    }
    */
}

// Classes pour la sérialisation JSON des scores
[System.Serializable]
public class ScoreEntry
{
    public string pseudo;
    public int participant_id;
    public int score;
    public string date;
}

[System.Serializable]
public class ScoreList
{
    public List<ScoreEntry> scores;
}