using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Diagnostics;

[System.Serializable]
public class HighlightableObject
{
    public Button button;
    public UnityEngine.UI.Image associatedImage;
    public string associatedText;
    public string gameObjectName;
    [HideInInspector]
    public Coroutine fadeCoroutine;
    public bool isSelected; // Flag to track if the object is selected
}

public class HighlightDetector : MonoBehaviour
{
    [SerializeField]
    private List<HighlightableObject> highlightableObjects;
    [SerializeField]
    private TextMeshProUGUI displayText;
    [SerializeField]
    private TextMeshProUGUI musculoText;
    [SerializeField]
    private TextMeshProUGUI skinText;
    [SerializeField]
    private TextMeshProUGUI neuroText;
    [SerializeField]
    private string musculoSource;
    [SerializeField]
    private string skinSource;
    [SerializeField]
    private string neuroSource;
    [SerializeField]
    private TextMeshProUGUI tempText;
    [SerializeField]
    private TextMeshProUGUI hrText;
    [SerializeField]
    private TextMeshProUGUI rrText;
    [SerializeField]
    private TextMeshProUGUI bpText;
    [SerializeField]
    private string tempSource;
    [SerializeField]
    private string hrSource;
    [SerializeField]
    private string rrSource;
    [SerializeField]
    private string bpSource;
    private HighlightableObject lastHighlightedObject;

    [SerializeField]
    private float fadeInDuration = 1f;
    [SerializeField]
    private float fadeOutDuration = 0.5f;

    void Update()
    {
        // Call the CheckSelectionStatus method for each object in highlightableObjects
        foreach (HighlightableObject obj in highlightableObjects)
        {
            CheckSelectionStatus(obj);
        }
    }

    void CheckSelectionStatus(HighlightableObject obj)
    {
        if (!obj.isSelected)
        {
            // Reset the alpha value for the associated image
            ResetImageAlpha(obj.associatedImage);
        }
    }

    void Start()
    {
        foreach (HighlightableObject obj in highlightableObjects)
        {
            obj.button.onClick.AddListener(() => HighlightObject(obj));
        }
        UpdateTextContents();
    }

    void HighlightObject(HighlightableObject obj)
    {
        if (lastHighlightedObject != obj)
        {
            DeselectObject(lastHighlightedObject);
            SelectObject(obj);
        }
    }

    void UpdateTextContents()
    {
        if (musculoText != null && musculoSource != null)
        {
            musculoText.text = "<b>Musculoskeletal:</b> " + musculoSource;
        }

        if (skinText != null && skinSource != null)
        {
            skinText.text = "<b>Skin:</b> " + skinSource;
        }

        if (neuroText != null && neuroSource != null)
        {
            neuroText.text = "<b>Neurological:</b> " + neuroSource;
        }

        if (tempText != null && tempSource != null)
        {
            tempText.text = "<b>Temp:</b> " + tempSource;
        }

        if (hrText != null && hrSource != null)
        {
            hrText.text = "<b>HR:</b> " + hrSource;
        }

        if (rrText != null && rrSource != null)
        {
            rrText.text = "<b>RR:</b> " + rrSource;
        }

        if (bpText != null && bpSource != null)
        {
            bpText.text = "<b>BP:</b> " + bpSource;
        }
    }


    void SelectObject(HighlightableObject obj)
    {
        if (obj.isSelected)
        {
            return; // Already selected, no need to reselect
        }

        // Deselect all other objects first
        foreach (HighlightableObject otherObj in highlightableObjects)
        {
            if (otherObj != obj)
            {
                if (otherObj.isSelected)
                {
                    DeselectObject(otherObj);
                }
                else
                {
                    ResetImageAlpha(otherObj.associatedImage);
                }
            }
        }


        obj.isSelected = true;

        // Check if the selected object is one of the ear objects
        bool isEarObject = IsEarObject(obj);

        if (isEarObject)
        {
            // Start fading both ear images simultaneously
            HighlightableObject otherEarObj = GetOtherEarObject(obj);
            obj.fadeCoroutine = StartCoroutine(FadeImageInOut(new List<UnityEngine.UI.Image> { obj.associatedImage, otherEarObj.associatedImage }, obj));
        }
        else
        {
            // Start fading the associated image for the selected object
            obj.fadeCoroutine = StartCoroutine(FadeImageInOut(new List<UnityEngine.UI.Image> { obj.associatedImage }, obj));
        }

        lastHighlightedObject = obj;
        DisplayText();
    }

    void DeselectObject(HighlightableObject obj)
    {
        if (obj != null && obj.isSelected)
        {
            // Reset the alpha of the associated image to 1 (fully opaque) immediately
            ResetImageAlpha(obj.associatedImage);

            // Optionally, reset the alpha of other associated images if needed
            if (IsEarObject(obj))
            {
                HighlightableObject otherEarObj = GetOtherEarObject(obj);
                ResetImageAlpha(otherEarObj.associatedImage);
            }

            // Stop the fading coroutine after resetting the alpha
            if (obj.fadeCoroutine != null)
            {
                StopCoroutine(obj.fadeCoroutine);
                obj.fadeCoroutine = null;
            }

            obj.isSelected = false;
        }
    }

    IEnumerator FadeImageInOut(List<UnityEngine.UI.Image> images, HighlightableObject obj)
    {
        while (obj.isSelected)
        {
            foreach (UnityEngine.UI.Image image in images)
            {
                yield return StartCoroutine(LerpImageAlpha(image, 0f, 1f, fadeInDuration)); // Fade in with custom duration
            }
            yield return new WaitForSeconds(0.25f); // Wait for 0.5 seconds

            foreach (UnityEngine.UI.Image image in images)
            {
                yield return StartCoroutine(LerpImageAlpha(image, 1f, 0f, fadeOutDuration)); // Fade out with custom duration
            }
            yield return new WaitForSeconds(0.5f); // Wait for 0.5 seconds
        }
    }

    IEnumerator LerpImageAlpha(UnityEngine.UI.Image image, float startAlpha, float targetAlpha, float duration)
    {
        float currentTime = 0f;
        Color startColor = image.color;
        Color targetColor = new Color(startColor.r, startColor.g, startColor.b, targetAlpha);

        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, currentTime / duration);
            image.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        image.color = targetColor;
    }

    void ResetImageAlpha(UnityEngine.UI.Image image)
    {
        if (image != null)
        {
            Color color = image.color;
            color.a = 1f; // Set the alpha to 1 (fully opaque)
            image.color = color;
        }
    }

    void DisplayText()
    {
        if (lastHighlightedObject != null)
        {
            string formattedText = $"[{lastHighlightedObject.gameObjectName}]: {lastHighlightedObject.associatedText}";
            displayText.text = formattedText;
        }
        else
        {
            displayText.text = "No object highlighted.";
        }
    }

    bool IsEarObject(HighlightableObject obj)
    {
        // Replace this with your logic to determine if the object is an ear object
        // For example, you could check if the associated image name or button name contains "Ear"
        return obj.associatedImage.gameObject.name.Contains("Ear");
    }

    HighlightableObject GetOtherEarObject(HighlightableObject earObj)
    {
        foreach (HighlightableObject obj in highlightableObjects)
        {
            if (obj != earObj && IsEarObject(obj))
            {
                return obj;
            }
        }

        return null;
    }
}
