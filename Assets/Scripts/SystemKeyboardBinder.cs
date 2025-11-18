using UnityEngine;
using TMPro;

public class SystemKeyboardBinder : MonoBehaviour
{
    [SerializeField] private TMP_InputField input;
    private TouchScreenKeyboard keyboard;

    void Awake()
    {
        if (!input) input = GetComponent<TMP_InputField>();
        input.onSelect.AddListener(_ => OpenKeyboard());
        input.onDeselect.AddListener(_ => CloseKeyboard());
    }

    void Update()
    {
        if (keyboard == null) return;

        // Sync du texte
        if (input.text != keyboard.text)
            input.text = keyboard.text;

        // Fermer si Done/Cancel/Hidden
        if (keyboard.status == TouchScreenKeyboard.Status.Done ||
            keyboard.status == TouchScreenKeyboard.Status.Canceled ||
            keyboard.status == TouchScreenKeyboard.Status.LostFocus)
        {
            CloseKeyboard();
        }
    }

    private void OpenKeyboard()
    {
        keyboard = TouchScreenKeyboard.Open(input.text, TouchScreenKeyboardType.Default, false, false, false, false);
    }

    private void CloseKeyboard()
    {
        if (keyboard != null) 
        { 
            keyboard.active = false; 
            keyboard = null; 
        }
    }
}
