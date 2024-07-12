using UnityEngine;
using UnityEngine.UI; // Necessary for interacting with UI elements like buttons

public class HistoryPanelToggle : MonoBehaviour
{
    // References to the GameObjects
    public GameObject gameObjectOne;
    public GameObject gameObjectTwo;
    public GameObject gameObjectThree;

    // References to the buttons
    public Button buttonOne;
    public Button buttonTwo;
    public Button buttonThree;

    void Start()
    {
        // Add listeners for button clicks
        buttonOne.onClick.AddListener(() => ToggleActive(gameObjectOne, gameObjectTwo, gameObjectThree));
        buttonTwo.onClick.AddListener(() => ToggleActive(gameObjectTwo, gameObjectOne, gameObjectThree));
        buttonThree.onClick.AddListener(() => ToggleActive(gameObjectThree, gameObjectOne, gameObjectTwo));
    }

    // Method to toggle the active states of the GameObjects
    void ToggleActive(GameObject activeObject, GameObject inactiveObject1, GameObject inactiveObject2)
    {
        // Activate the selected object
        activeObject.SetActive(true);

        // Deactivate the other objects
        inactiveObject1.SetActive(false);
        inactiveObject2.SetActive(false);
    }
}
