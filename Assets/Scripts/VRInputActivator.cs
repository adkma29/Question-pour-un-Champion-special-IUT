using UnityEngine;

public class VRInputActivator : MonoBehaviour
{
    // Glissez votre bouton invisible ici
    public GameObject boutonPourClavierVR;

    void Start()
    {
        // OVRManager.isHmdPresent vérifie si un casque Oculus est connecté et actif.
        bool estEnModeVR = OVRManager.isHmdPresent;

        if (boutonPourClavierVR != null)
        {
            // On n'active le bouton pour le clavier VR QUE si un casque est détecté.
            boutonPourClavierVR.SetActive(estEnModeVR);
        }
    }
}