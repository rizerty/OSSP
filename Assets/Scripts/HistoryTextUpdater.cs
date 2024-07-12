using UnityEngine;
using TMPro;  // Essential for working with TextMeshPro

public class HistoryTextUpdater : MonoBehaviour
{
    [SerializeField]
    private TMP_Text textComponent;  // Reference to the TextMeshPro component

    [SerializeField]
    private TMP_Text textComponent2;  // Reference to the TextMeshPro component

    [SerializeField]
    private TMP_Text preventativeComponent;

    [TextArea(3, 10)]
    public string textToDisplay = "Enter your text here...";  // Editable in Inspector
    [TextArea(3, 10)]
    public string growthText = "Growth: Analysis of growth patterns and factors influencing growth.";
    [TextArea(3, 10)]
    public string developmentalText = "Developmental: Insights into developmental stages and milestones.";
    [TextArea(3, 10)]
    public string medicalText = "Medical: Detailed description of medical conditions or treatments.";
    [TextArea(3, 10)]
    public string preventativeText = "Preventative: Immunization history and such";
    [TextArea(3, 10)]
    public string familyMedText = "Family Medical: Detailed description of family medical conditions or treatments.";
    [TextArea(3, 10)]
    public string socialHistoryText = "Social: Where did they grow up, where do they live, etc";

    // Initialize with default text
    void Start()
    {
        UpdateTextContent();
    }

    // Update the displayed text
    public void UpdateTextContent()
    {
        if (textComponent != null)
            textComponent.text = textToDisplay;
        else
            Debug.LogError("Text component not assigned.");
        if (textComponent2 != null)
            textComponent2.text = textToDisplay;
        else
            Debug.LogError("Text component2 not assigned.");
        if (preventativeComponent != null)
            preventativeComponent.text = preventativeText;
        else
            Debug.LogError("Preventative component not assigned.");
    }

    // Change the text to Medical information
    public void SetMedicalText()
    {
        
        if (textComponent != null)
            textComponent.text = medicalText;
        else
            Debug.LogError("Text component not assigned.");
    }

    // Change the text to Developmental information
    public void SetDevelopmentalText()
    {
        
        if (textComponent != null)
            textComponent.text = developmentalText;
        else
            Debug.LogError("Text component not assigned.");
    }

    // Change the text to Growth information
    public void SetGrowthText()
    {
        
        if (textComponent != null)
            textComponent.text = growthText;
        else
            Debug.LogError("Text component not assigned.");
    }

    public void SetSocialText()
    {

        if (textComponent2 != null)
            textComponent2.text = socialHistoryText;
        else
            Debug.LogError("Text component not assigned.");
    }

    public void SetFamMedText()
    {

        if (textComponent2 != null)
            textComponent2.text = familyMedText;
        else
            Debug.LogError("Text component not assigned.");
    }
}

