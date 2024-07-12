using System.Diagnostics;
using UnityEngine;

public class SoundSet : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip audioClip; // Assign the AudioClip asset in the Inspector

    void Update()
    {
        if (audioSource != null && audioClip != null)
        {
            audioSource.clip = audioClip; // Set the AudioClip to the AudioSource
        }
      
    }

    // Other methods to control the AudioSource, like Play(), Pause(), Stop(), etc.
}
