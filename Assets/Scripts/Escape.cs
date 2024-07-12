using UnityEngine;
using static System.Net.Mime.MediaTypeNames;

public class Escape : MonoBehaviour
{
    void Update()
    {
        // Check if the Escape key is pressed
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Quit the application
            UnityEngine.Application.Quit();
        }
    }
}

 

