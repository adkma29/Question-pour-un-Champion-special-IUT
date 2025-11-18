using System.Collections;
using UnityEngine;

public class Object3DFeedbackAnimator : MonoBehaviour
{
    [Header("Références")]
    public GestionnaireQuestions gestionnaireQuestions;

    [Header("Couleurs de Feedback")]
    public Color couleurJuste = Color.green;
    public Color couleurFausse = Color.red;

    [Header("Paramètres d'Animation")]
    public float tempsClignotement = 0.15f;
    public int nombreFlashes = 2;

    private Renderer objetRenderer;
    private Material materialObjet;
    private Coroutine coroutineEnCours;

    void Start()
    {
        objetRenderer = GetComponent<Renderer>();
        if (objetRenderer != null)
        {
            materialObjet = objetRenderer.material;
        }
    }

    public void AnimerReponseJuste()
    {
        if (coroutineEnCours != null)
        {
            StopCoroutine(coroutineEnCours);
        }
        coroutineEnCours = StartCoroutine(AnimerClignotement(couleurJuste));
    }

    public void AnimerReponseFausse()
    {
        if (coroutineEnCours != null)
        {
            StopCoroutine(coroutineEnCours);
        }
        coroutineEnCours = StartCoroutine(AnimerClignotement(couleurFausse));
    }

    private IEnumerator AnimerClignotement(Color couleurCible)
    {
        Color couleurDepart = materialObjet.color;
        
        for (int i = 0; i < nombreFlashes; i++)
        {
            materialObjet.color = couleurCible;
            yield return new WaitForSeconds(tempsClignotement);
            materialObjet.color = couleurDepart;
            yield return new WaitForSeconds(tempsClignotement);
        }
        
        coroutineEnCours = null;
    }
}