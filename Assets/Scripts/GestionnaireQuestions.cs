using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GestionnaireQuestions : MonoBehaviour
{
    [Header("Dépendances")]
    public APIManager apiManager;

    [Header("Éléments du Quiz")]
    public TextMeshProUGUI champTexteQuestion;
    public TextMeshProUGUI champTexteCompteur;
    public TextMeshProUGUI champTexteTheme;
    public Button[] boutonsReponse;
    public TextMeshProUGUI[] champsTexteReponses;
    public Object3DFeedbackAnimator[] buttonAnimators;

    [Header("Panneaux d'Écrans (Canvas Groups)")]
    public CanvasGroup panelEcranAccueil;
    public CanvasGroup panelEcranJeu;
    public CanvasGroup panelFeedback;
    public CanvasGroup panelEcranFinal;
    public CanvasGroup panelCreationPseudo;

    [Header("Contenu des Panneaux")]
    public TextMeshProUGUI texteTitreFeedback;
    public TextMeshProUGUI texteExplicationFeedback;
    public TextMeshProUGUI texteMessageDynamique; 
    public TextMeshProUGUI texteScoreFinal;
    public TextMeshProUGUI texteGagnant; 
    
    [Header("Chronomètre")]
    public float tempsParQuestion = 15f;
    public Image timerCirculaireImage;

    [Header("Effets Sonores")]
    public AudioClip sonBonneReponse;
    public AudioClip sonMauvaiseReponse;
    
    [Header("Musiques d'Ambiance")]
    public AudioClip musiqueIntro;              // Musique du lancement jusqu'à l'écran de jeu
    public AudioClip musiqueReflexion;          // Musique pendant les questions
    public AudioClip sonApplaudissements;       // Applaudissements pour bonne réponse
    public AudioClip sonDeception;              // Son de déception pour mauvaise réponse
    public AudioClip musiqueEcranFinal;         // Musique de l'écran final
    
    [Header("Paramètres Audio")]
    public float dureeSonsReaction = 7f;        // Durée max des sons de réaction (applaudissements/déception)
    public float dureeFadeOut = 1f;             // Durée du fondu de sortie (en secondes)

    private AudioSource audioSource;
    private AudioSource musiqueSource;          // Source dédiée pour les musiques en boucle
    private AudioSource sonsReactionSource;     // Source dédiée pour les sons de réaction
    private List<Question> questionsDuQuiz;
    private int indexQuestionActuelle;
    private int score = 0;
    private Coroutine chronoCoroutine;

    [Header("Animations")]
    public float tempsDeFondu = 0.3f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
        // Création d'une source audio supplémentaire pour les musiques
        GameObject musiqueObj = new GameObject("MusiqueSource");
        musiqueObj.transform.SetParent(transform);
        musiqueSource = musiqueObj.AddComponent<AudioSource>();
        musiqueSource.loop = true;
        musiqueSource.volume = 0.5f; // Volume ajustable
        
        // Création d'une source audio pour les sons de réaction (applaudissements/déception)
        GameObject sonsObj = new GameObject("SonsReactionSource");
        sonsObj.transform.SetParent(transform);
        sonsReactionSource = sonsObj.AddComponent<AudioSource>();
        sonsReactionSource.loop = false;
        sonsReactionSource.volume = 0.8f;
        
        StartCoroutine(FadeOut(panelEcranJeu, 0f));
        StartCoroutine(FadeOut(panelFeedback, 0f));
        StartCoroutine(FadeOut(panelEcranFinal, 0f));
        StartCoroutine(FadeOut(panelCreationPseudo, 0f));
        StartCoroutine(FadeIn(panelEcranAccueil, 0.5f));
        
        // Lance la musique d'intro dès le démarrage
        JouerMusique(musiqueIntro);

        for (int i = 0; i < boutonsReponse.Length; i++)
        {
            int index = i;
            boutonsReponse[i].onClick.RemoveAllListeners();
            boutonsReponse[i].onClick.AddListener(() => VerifierReponse(index));
        }
    }

    public void StartGame()
    {
        // ⚠️ NOUVEAU : Génération automatique du pseudo, pas d'input utilisateur !
        Debug.LogError("🎮 [GestionnaireQuestions] StartGame() → Transition vers panel pseudo");
        
        // Transition de l'écran d'accueil vers le panel du pseudo (ancien panelCreationPseudo)
        StartCoroutine(TransitionAvecGenerationPseudo());
    }
    
    private IEnumerator TransitionAvecGenerationPseudo()
    {
        // Transition visuelle : Écran d'accueil → Panel pseudo
        yield return StartCoroutine(Transition(panelEcranAccueil, panelCreationPseudo));
        
        Debug.LogError("✅ [GestionnaireQuestions] Transition terminée, génération du pseudo...");
        
        // Trouve le générateur de pseudo dans la scène
        PseudoAutoGenerator generateur = FindObjectOfType<PseudoAutoGenerator>();
        if (generateur != null)
        {
            Debug.LogError("✅ [GestionnaireQuestions] PseudoAutoGenerator trouvé ! Lancement...");
            generateur.GenererEtValiderPseudo();
        }
        else
        {
            Debug.LogError("❌ [GestionnaireQuestions] PseudoAutoGenerator NON TROUVÉ ! Lancement quiz quand même...");
            LancerChargementEtQuiz();
        }
    }
    
    public void LancerChargementEtQuiz()
    {
        apiManager.LancerChargementQuestions();
    }
    
    public void StartQuiz(List<Question> questionsCompletes)
    {
        Shuffle(questionsCompletes);
        questionsDuQuiz = questionsCompletes.GetRange(0, Mathf.Min(10, questionsCompletes.Count));

        indexQuestionActuelle = 0;
        score = 0;
        
        // Transition: Panel pseudo → Panel jeu
        Debug.LogError("🎮 [GestionnaireQuestions] StartQuiz() → Transition vers écran de jeu");
        StartCoroutine(TransitionVersPanelJeu());
    }
    
    private IEnumerator TransitionVersPanelJeu()
    {
        // Fade out du panel pseudo, fade in du panel jeu
        yield return StartCoroutine(Transition(panelCreationPseudo, panelEcranJeu));
        
        Debug.LogError("✅ [GestionnaireQuestions] Transition terminée, affichage première question");
        
        // Change la musique : passe de l'intro à la musique de réflexion
        JouerMusique(musiqueReflexion);
        
        AfficherQuestion();
    }

    private void AfficherQuestion()
    {
        if (indexQuestionActuelle < questionsDuQuiz.Count)
        {
            SetBoutonsInteractifs(true);
            Question q = questionsDuQuiz[indexQuestionActuelle];

            champTexteCompteur.text = $"Question {indexQuestionActuelle + 1} / {questionsDuQuiz.Count}";
            champTexteTheme.text = q.question_theme;
            champTexteQuestion.text = q.question_text;
                
            List<string> reponses = new List<string> { q.correct_answer, q.wrong_answer_1, q.wrong_answer_2, q.wrong_answer_3 };
            Shuffle(reponses);

            for (int i = 0; i < boutonsReponse.Length; i++)
            {
                champsTexteReponses[i].text = reponses[i];
            }
            LancerChrono();
        }
        else // S'il n'y a plus de questions
        {
            string pseudoJoueur = PlayerPrefs.GetString("PseudoJoueur", "inconnu");
            int idParticipant = PlayerPrefs.GetInt("IDParticipant", 0);
            apiManager.EnvoyerScore(pseudoJoueur, idParticipant, score);
            
            // --- DÉBUT DES MODIFICATIONS ---

            // Affiche seulement le score, sans le texte "VOTRE SCORE EST DE :"
            texteScoreFinal.text = $"{score} / {questionsDuQuiz.Count}";

            if (texteGagnant != null)
            {
                // On s'assure que les deux textes sont cachés au départ
                texteGagnant.gameObject.SetActive(false);

                // Condition SI le score est suffisant (5/10 minimum)
                if (score >= 5)
                {
                    string idFormatte = idParticipant.ToString("D4");
                    texteGagnant.text = $"Bravo {pseudoJoueur} ! Tu es éligible au jeu concours \nVa vite t'inscrire sur le formulaire pour tenter ta chance !" + $"\n<align=\"center\">N'oublie pas, ton numéro est le : <b>{idFormatte}</b></align>";
                    texteGagnant.gameObject.SetActive(true);
                }
                // Condition SINON (si le score est trop bas)
                else
                {
                    texteGagnant.text = $"Ahouu désolé {pseudoJoueur}...\n Tu n'es pas éligible pour le tirage au sort cette fois-ci.";
                    texteGagnant.gameObject.SetActive(true);
                }
            }
            // --- FIN DES MODIFICATIONS ---
            
            // Lance la musique de l'écran final
            JouerMusique(musiqueEcranFinal);

            StartCoroutine(Transition(panelEcranJeu, panelEcranFinal));
        }
    }

    public void VerifierReponse(int indexBoutonClique)
    {
        if (chronoCoroutine != null) StopCoroutine(chronoCoroutine);
        SetBoutonsInteractifs(false);

        if (indexBoutonClique == -1)
        {
            // Joue le son de déception pour le temps écoulé
            JouerSonReaction(sonDeception);
            if (sonMauvaiseReponse != null)
                audioSource.PlayOneShot(sonMauvaiseReponse);
            
            StartCoroutine(SequenceFeedback("TEMPS_ECOULE"));
            return;
        }

        Question q = questionsDuQuiz[indexQuestionActuelle];
        string reponseChoisie = champsTexteReponses[indexBoutonClique].text;

        if (reponseChoisie == q.correct_answer)
        {
            score++;
            buttonAnimators[indexBoutonClique].AnimerReponseJuste();
            
            // Joue les applaudissements (limités en durée) ET le son de bonne réponse
            JouerSonReaction(sonApplaudissements);
            if (sonBonneReponse != null)
                audioSource.PlayOneShot(sonBonneReponse);
        }
        else
        {
            buttonAnimators[indexBoutonClique].AnimerReponseFausse();
            
            // Joue le son de déception (limité en durée) ET le son de mauvaise réponse
            JouerSonReaction(sonDeception);
            if (sonMauvaiseReponse != null)
                audioSource.PlayOneShot(sonMauvaiseReponse);
            
            for(int i = 0; i < champsTexteReponses.Length; i++)
            {
                if(champsTexteReponses[i].text == q.correct_answer)
                {
                    buttonAnimators[i].AnimerReponseJuste();
                    break;
                }
            }
        }
        
        StartCoroutine(SequenceFeedback(reponseChoisie));
    }

    private IEnumerator SequenceFeedback(string reponseChoisie)
    {
        Question q = questionsDuQuiz[indexQuestionActuelle];
        texteExplicationFeedback.text = q.explanation;

        if (reponseChoisie == q.correct_answer)
        {
            texteTitreFeedback.text = "BIEN JOUÉ !!";
            if (texteMessageDynamique != null)
            {
                texteMessageDynamique.text = "ÇA DE WIZ !!!";
            }
        }
        else
        {
            texteTitreFeedback.text = (reponseChoisie == "TEMPS_ECOULE") ? "Temps écoulé !" : "COUP DUR...";
            if (texteMessageDynamique != null)
            {
                texteMessageDynamique.text = "ACCROCHE-TOI !";
            }
        }

        yield return StartCoroutine(Transition(panelEcranJeu, panelFeedback)); 
        yield return new WaitForSeconds(7);
        
        indexQuestionActuelle++;
        
        if (indexQuestionActuelle < questionsDuQuiz.Count)
        {
            yield return StartCoroutine(Transition(panelFeedback, panelEcranJeu));
        }
        else
        {
            yield return StartCoroutine(FadeOut(panelFeedback, 0.5f));
        }

        AfficherQuestion();
    }
    
    private void LancerChrono()
    {
        if (chronoCoroutine != null) StopCoroutine(chronoCoroutine);
        chronoCoroutine = StartCoroutine(ChronoRoutine());
    }

    private IEnumerator ChronoRoutine()
    {
        float tempsRestant = tempsParQuestion;
        if (timerCirculaireImage != null) timerCirculaireImage.fillAmount = 1f;

        while (tempsRestant > 0)
        {
            tempsRestant -= Time.deltaTime;
            
            if (timerCirculaireImage != null)
            {
                timerCirculaireImage.fillAmount = tempsRestant / tempsParQuestion;
            }
            
            yield return null;
        }
        
        if (timerCirculaireImage != null) timerCirculaireImage.fillAmount = 0f;
        VerifierReponse(-1); 
    }

    public void RetourAccueil()
    {
        // Relance la musique d'intro quand on revient à l'accueil
        JouerMusique(musiqueIntro);
        StartCoroutine(Transition(panelEcranFinal, panelEcranAccueil));
    }
    
    // ----- Gestion des Musiques -----
    private void JouerMusique(AudioClip musique)
    {
        if (musiqueSource != null && musique != null)
        {
            if (musiqueSource.clip != musique) // Évite de redémarrer la même musique
            {
                musiqueSource.Stop();
                musiqueSource.clip = musique;
                musiqueSource.Play();
            }
        }
    }
    
    private void ArreterMusique()
    {
        if (musiqueSource != null)
        {
            musiqueSource.Stop();
        }
    }
    
    // ----- Gestion des Sons de Réaction (limités en durée avec fade out) -----
    private void JouerSonReaction(AudioClip son)
    {
        if (sonsReactionSource != null && son != null)
        {
            // Arrête le son précédent et sa coroutine de fade s'il y en a
            StopAllCoroutines(); // Alternative : garder une référence à la coroutine spécifique
            sonsReactionSource.Stop();
            
            // Réinitialise le volume à 100%
            sonsReactionSource.volume = 0.8f;
            
            sonsReactionSource.clip = son;
            sonsReactionSource.Play();
            
            // Lance le fade out automatique après la durée définie
            StartCoroutine(ArreterSonAvecFadeOut(dureeSonsReaction));
        }
    }
    
    private IEnumerator ArreterSonAvecFadeOut(float duree)
    {
        // Attend que le son se termine naturellement ou atteigne la durée max
        float tempsEcoule = 0f;
        
        // Attend jusqu'à ce que le son se termine OU que la durée max soit atteinte
        while (tempsEcoule < duree && sonsReactionSource != null && sonsReactionSource.isPlaying)
        {
            tempsEcoule += Time.deltaTime;
            yield return null;
        }
        
        // Si le son joue encore après la durée max, lance le fade out
        if (sonsReactionSource != null && sonsReactionSource.isPlaying)
        {
            float volumeInitial = sonsReactionSource.volume;
            float tempsFade = 0f;
            
            while (tempsFade < dureeFadeOut)
            {
                tempsFade += Time.deltaTime;
                float pourcentage = 1f - (tempsFade / dureeFadeOut); // De 1 à 0
                sonsReactionSource.volume = volumeInitial * pourcentage;
                yield return null;
            }
            
            // Arrête complètement le son et restaure le volume
            sonsReactionSource.Stop();
            sonsReactionSource.volume = volumeInitial;
        }
    }

    // ----- Routines d'Animation -----
    private IEnumerator FadeIn(CanvasGroup group, float duration)
    {
        if (group == null) yield break;
        group.gameObject.SetActive(true);
        group.interactable = false;
        group.blocksRaycasts = false;
        float counter = 0f;
        while(counter < duration)
        {
            counter += Time.deltaTime;
            group.alpha = Mathf.Lerp(0, 1, counter / duration);
            yield return null;
        }
        group.interactable = true;
        group.blocksRaycasts = true;
    }

    private IEnumerator FadeOut(CanvasGroup group, float duration)
    {
        if (group == null) yield break;
        group.interactable = false;
        group.blocksRaycasts = false;
        float counter = 0f;
        while(counter < duration)
        {
            counter += Time.deltaTime;
            group.alpha = Mathf.Lerp(1, 0, counter / duration);
            yield return null;
        }
        group.gameObject.SetActive(false);
    }

    private IEnumerator Transition(CanvasGroup groupOut, CanvasGroup groupIn)
    {
        yield return StartCoroutine(FadeOut(groupOut, tempsDeFondu));
        yield return StartCoroutine(FadeIn(groupIn, tempsDeFondu));
    }

    // Dans GestionnaireQuestions.cs

    // AJOUTEZ CETTE FONCTION UPDATE
    // void Update()
    // {
    //     // Si on appuie sur la touche "P", on simule une victoire
    //     if (Input.GetKeyDown(KeyCode.P))
    //     {
    //         Debug.Log("### SIMULATION DE VICTOIRE ###");
    //         SimulerFinDePartie(18); // Simule un score de 18/20
    //     }

    //     // Si on appuie sur la touche "L", on simule une défaite
    //     if (Input.GetKeyDown(KeyCode.L))
    //     {
    //         Debug.Log("### SIMULATION DE DÉFAITE ###");
    //         SimulerFinDePartie(5); // Simule un score de 5/20
    //     }
    // }

    // // AJOUTEZ CETTE FONCTION DE SIMULATION
    // public void SimulerFinDePartie(int scoreSimule)
    // {
    //     // On s'assure que les listes ne sont pas vides pour éviter les erreurs
    //     if (questionsDuQuiz == null)
    //     {
    //         questionsDuQuiz = new List<Question>(new Question[20]);
    //     }

    //     // On force le score et l'index de la question
    //     score = scoreSimule;
    //     indexQuestionActuelle = questionsDuQuiz.Count;

    //     // On désactive tous les panneaux pour partir d'une base propre
    //     panelEcranAccueil.gameObject.SetActive(false);
    //     panelCreationPseudo.gameObject.SetActive(false);
    //     // Assurez-vous d'avoir une référence au panelInfoParticipant si ce n'est pas le cas
    //     // panelInfoParticipant.gameObject.SetActive(false); 
    //     panelEcranJeu.gameObject.SetActive(true); // On active le panel de jeu pour qu'il puisse être désactivé par la transition

    //     // On appelle la fonction qui gère la fin du jeu
    //     AfficherQuestion();
    // }

    // ----- Fonctions Utilitaires -----
    private void SetBoutonsInteractifs(bool etat) { foreach (Button b in boutonsReponse) { b.interactable = etat; } }
    private void Shuffle<T>(List<T> list) { int n = list.Count; while (n > 1) { n--; int k = Random.Range(0, n + 1); T v = list[k]; list[k] = list[n]; list[n] = v; } }
}