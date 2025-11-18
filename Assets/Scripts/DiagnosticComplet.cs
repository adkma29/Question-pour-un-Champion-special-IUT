using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class DiagnosticComplet : MonoBehaviour
{
    void Start()
    {
        Debug.Log("═══════════════════════════════════════════════════════");
        Debug.Log("🔍 DIAGNOSTIC COMPLET - DÉMARRAGE");
        Debug.Log("═══════════════════════════════════════════════════════");
        
        // 1. Trouver le GestionnaireJoueur
        GestionnaireJoueur gestionnaire = FindObjectOfType<GestionnaireJoueur>();
        if (gestionnaire != null)
        {
            Debug.Log($"✅ GestionnaireJoueur trouvé sur: {gestionnaire.gameObject.name}");
            Debug.Log($"   - GameObject actif: {gestionnaire.gameObject.activeInHierarchy}");
            Debug.Log($"   - Script enabled: {gestionnaire.enabled}");
        }
        else
        {
            Debug.LogError("❌ AUCUN GestionnaireJoueur trouvé dans la scène !");
        }
        
        // 2. Trouver tous les boutons
        Button[] buttons = FindObjectsOfType<Button>(true); // true = inclure les inactifs
        Debug.Log($"\n📊 Nombre total de boutons: {buttons.Length}");
        foreach (Button btn in buttons)
        {
            Debug.Log($"   - Bouton: {btn.gameObject.name}");
            Debug.Log($"     • Actif: {btn.gameObject.activeInHierarchy}");
            Debug.Log($"     • Interactable: {btn.interactable}");
            Debug.Log($"     • Listeners: {btn.onClick.GetPersistentEventCount()}");
            
            // Vérifier si le bouton a des listeners
            if (btn.onClick.GetPersistentEventCount() > 0)
            {
                for (int i = 0; i < btn.onClick.GetPersistentEventCount(); i++)
                {
                    var target = btn.onClick.GetPersistentTarget(i);
                    var methodName = btn.onClick.GetPersistentMethodName(i);
                    Debug.Log($"       → Listener {i}: {(target != null ? target.name : "NULL")}.{methodName}");
                }
            }
        }
        
        // 3. Trouver les InputFields
        TMP_InputField[] inputs = FindObjectsOfType<TMP_InputField>(true);
        Debug.Log($"\n📝 Nombre total d'InputFields: {inputs.Length}");
        foreach (var input in inputs)
        {
            Debug.Log($"   - InputField: {input.gameObject.name}");
            Debug.Log($"     • Actif: {input.gameObject.activeInHierarchy}");
            Debug.Log($"     • Interactable: {input.interactable}");
            Debug.Log($"     • Texte actuel: '{input.text}'");
        }
        
        // 4. Vérifier EventSystem
        EventSystem eventSystem = FindObjectOfType<EventSystem>();
        if (eventSystem != null)
        {
            Debug.Log($"\n✅ EventSystem trouvé: {eventSystem.gameObject.name}");
            Debug.Log($"   - Actif: {eventSystem.gameObject.activeInHierarchy}");
            Debug.Log($"   - Enabled: {eventSystem.enabled}");
        }
        else
        {
            Debug.LogError("\n❌ AUCUN EventSystem dans la scène ! Les clics UI ne fonctionneront PAS !");
        }
        
        // 5. Vérifier les Canvas
        Canvas[] canvases = FindObjectsOfType<Canvas>(true);
        Debug.Log($"\n🖼️ Nombre total de Canvas: {canvases.Length}");
        foreach (var canvas in canvases)
        {
            Debug.Log($"   - Canvas: {canvas.gameObject.name}");
            Debug.Log($"     • Render Mode: {canvas.renderMode}");
            Debug.Log($"     • Actif: {canvas.gameObject.activeInHierarchy}");
            
            GraphicRaycaster raycaster = canvas.GetComponent<GraphicRaycaster>();
            Debug.Log($"     • GraphicRaycaster: {(raycaster != null ? "✅" : "❌ MANQUANT")}");
        }
        
        Debug.Log("\n═══════════════════════════════════════════════════════");
        Debug.Log("🔍 DIAGNOSTIC TERMINÉ");
        Debug.Log("═══════════════════════════════════════════════════════\n");
    }
    
    void Update()
    {
        // Test touche T pour appeler directement la validation
        if (Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("\n🔥🔥🔥 TOUCHE T - TEST DIRECT ValiderPseudo() 🔥🔥🔥");
            GestionnaireJoueur gestionnaire = FindObjectOfType<GestionnaireJoueur>();
            if (gestionnaire != null)
            {
                gestionnaire.ValiderPseudo();
            }
            else
            {
                Debug.LogError("❌ GestionnaireJoueur introuvable !");
            }
        }
        
        // Détection de clic souris pour debug
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log($"🖱️ CLIC SOURIS détecté à la position: {Input.mousePosition}");
            
            // Vérifier ce qui est sous le curseur
            PointerEventData eventData = new PointerEventData(EventSystem.current);
            eventData.position = Input.mousePosition;
            var results = new System.Collections.Generic.List<RaycastResult>();
            EventSystem.current.RaycastAll(eventData, results);
            
            Debug.Log($"   Nombre d'objets UI touchés: {results.Count}");
            foreach (var result in results)
            {
                Debug.Log($"      → {result.gameObject.name}");
            }
        }
    }
}
