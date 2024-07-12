using UnityEngine;
using TMPro;  // Essential for working with TextMeshPro

public class PreveTextUpdater : MonoBehaviour
{
    [SerializeField]
    private TMP_Text screeningTextComponent;  // Reference to the TextMeshPro component

    [TextArea(3, 10)]
    public string screeningString = "Enter screening details here...";  // Editable in Inspector

    // Initialize with default text
    void Start()
    {
        UpdateTextContent();
    }

    // Update the displayed text
    public void UpdateTextContent()
    {
        if (screeningTextComponent != null)
            screeningTextComponent.text = screeningString;
        else
            Debug.LogError("Screening Text component not assigned.");
    }
}

