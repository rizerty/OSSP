using System;
using System.Diagnostics;
using System.IO;
using System.Collections;
using HuggingFace.API;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Scorm;

using Microphone = Estrada.Microphone;


public class SpeechRecognitionTest : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button stopButton;
    [SerializeField] private Button sendButton;
    [SerializeField] private TextMeshProUGUI text;

    // Start microphone and connect it to AudioSource
    const string deviceName = null;
    const int length = 10;
    const int frequency = 44100;
    const bool loop = false;

    [SerializeField] private AudioClip clip;
    private byte[] bytes;
    private bool recording;
    [SerializeField] private AudioSource audioSource;

    private IEnumerator Start()
    {
        // Get permission
        if (Microphone.RequiresPermission())
        {
            yield return Microphone.RequestPermission();
            if (!Microphone.HasPermission())
            {
                UnityEngine.Debug.LogError("Permission to record a microphone is not granted");
                yield break;
            }
        }
        
        //audioSource = gameObject.AddComponent<AudioSource>();

        // Setting up our Start and Stop button
        startButton.onClick.AddListener(StartRecording);
        stopButton.onClick.AddListener(StopRecording);
        sendButton.onClick.AddListener(Query);

    }

    //private void Start()
    //{
    // Seeking permission to use microphone
    // if (!Microphone.HasPermission())
    // {
    // Microphone.RequestPermission();
    //  }

    // Setting up our audio source
    //  const string deviceName = null;
    // const int length = 10;
    // const int frequency = 44100;
    // const bool loop = false;
    // var audioSource = gameObject.AddComponent<AudioSource>();



    // Setting up our Start and Stop button
    //startButton.onClick.AddListener(StartRecording);
    //stopButton.onClick.AddListener(StopRecording);
    //sendButton.onClick.AddListener(Query);
    //stopButton.interactable = false;



    void Update()
    {
        if (recording && Microphone.GetPosition(null) >= clip.samples)
        {
            StopRecording();
        }
    }

    void StartRecording()
    {
        // AudioSource clip assignment
        audioSource.clip = Microphone.Start(deviceName, loop, length, frequency);

        // Also assign to Clip field on this component
        clip = audioSource.clip;

        
        text.color = Color.white;
        text.text = "Recording...";
        startButton.interactable = false;
        stopButton.interactable = true;
        //clip = Microphone.Start(null, false, 10, 44100);
        recording = true;
    }

    void StopRecording()
    {

        var position = Microphone.GetPosition(null);
        Microphone.End(null);
        var samples = new float[position * clip.channels];
        clip.GetData(samples, 0);
        bytes = EncodeAsWAV(samples, clip.frequency, clip.channels);
        recording = false;
        //File.WriteAllBytes(Application.dataPath + "/test.wav", bytes); This saves a WAV file to the Assets folder
        SendRecording();
    }

    void SendRecording()
    {
        text.color = Color.yellow;
        text.text = "Sending...";
        stopButton.interactable = false;
        HuggingFaceAPI.AutomaticSpeechRecognition(bytes, response =>
        {
            text.color = Color.white;
            text.text = response;
            startButton.interactable = true;
        }, error =>
        {
            text.color = Color.red;
            text.text = "Endpoints unavailable. Please re-record and send again.";
            startButton.interactable = true;
        });
    }

    byte[] EncodeAsWAV(float[] samples, int frequency, int channels)
    {
        using (var memoryStream = new MemoryStream(44 + samples.Length * 2))
        {
            using (var writer = new BinaryWriter(memoryStream))
            {
                writer.Write("RIFF".ToCharArray());
                writer.Write(36 + samples.Length * 2);
                writer.Write("WAVE".ToCharArray());
                writer.Write("fmt ".ToCharArray());
                writer.Write(16);
                writer.Write((ushort)1);
                writer.Write((ushort)channels);
                writer.Write(frequency);
                writer.Write(frequency * channels * 2);
                writer.Write((ushort)(channels * 2));
                writer.Write((ushort)16);
                writer.Write("data".ToCharArray());
                writer.Write(samples.Length * 2);

                foreach (var sample in samples)
                {
                    writer.Write((short)(sample * short.MaxValue));
                }
            }
            return memoryStream.ToArray();
        }
    }

    void Query()
    {
        GameObject currentSim = GameObject.FindGameObjectWithTag("InterSource");
        string inputText = text.text;
        string[] candidates = null; // Declare the candidates array outside the if blocks

        if (currentSim.GetComponent<EventManager>().Phase1Status == true)
        {
            //string inputText = text.text;
            candidates = new string[] {
            "Hello, my name is and I am a speech language pathologist.",
            "Can I ask you some questions?",
            "What is your full name?",
            "What is your date of birth?",
            "What is your home address?",
            "What is the current month and year?",
            "Where are we right now?",
            "What did you have for lunch today?",
            "Do you have difficulty swallowing?",
            "I am going to perform a quick oral mech exam and swallow screen to look at your oral structures and their function related to swallowing. Would that be okay?"
        };
        }
        else if (currentSim.GetComponent<EventManager>().Phase2Status == true)
        {
            candidates = new string[] {
                "Can I observe your face at rest?",
            "Can I observe your lips at rest?",
            "Can I observe your jaw at rest?",
            "Please smile big.",
            "Please pucker your lips like you are kissing while I apply resistance with a tongue depressor.",
            "Please alternate puckering your lips and smiling. Like oo ee oo ee.",
            "Please puff out your cheeks.",
            "Please stick out your tongue. I'm going to place a swab on your tongue. Please tell me what you taste.",
            "Please clench your teeth and I will feel the muscles on your face.",
            "Please keep your mouth open and don't let me shut it.",
            "Move your jaw, side to side.",
            "Please open your mouth and say aah so I can check your dention, alignment, and oral structures.",
            "Please cough for me as strong as you can.",
            "Please take a breath and say aaaa for me as long as you can.",
            "I'm going to place my fingers on your throat and feel as you swallow.",
            "Shrug your shoulders and please don't let me put them down.",
            "Please turn your head left and right so I can feel the muscles on your neck.",
            "Please open your mouth and stick out your tongue.",
            "Please move your tongue in a clockwise motion starting in the left corner of your lips."
            };
        }

            HuggingFaceAPI.SentenceSimilarity(inputText, OnSuccess, OnError, candidates);
        
    }

    // Modified OnSuccess function to label the similarity values
    void OnSuccess(float[] result)
    {
        string[] candidates = null; // Declare the candidates array outside the if blocks
        GameObject currentSim = GameObject.FindGameObjectWithTag("InterSource");

        if (currentSim.GetComponent<EventManager>().Phase1Status == true)
        {
            candidates = new string[] {
            "Hello, my name is and I am a speech language pathologist.",
            "Can I ask you some questions?",
            "What is your full name?",
            "What is your date of birth?",
            "What is your home address?",
            "What is the current month and year?",
            "Where are we right now?",
            "What did you have for lunch today?",
            "Do you have difficulty swallowing?",
            "I am going to perform a quick oral mech exam and swallow screen to look at your oral structures and their function related to swallowing. Would that be okay?"
        };

        }
        else if (currentSim.GetComponent<EventManager>().Phase2Status == true)
        {
            candidates = new string[] {
            "Can I observe your face at rest?",
            "Can I observe your lips at rest?",
            "Can I observe your jaw at rest?",
            "Please smile big.",
            "Please pucker your lips like you are kissing while I apply resistance with a tongue depressor.",
            "Please alternate puckering your lips and smiling. Like oo ee oo ee.",
            "Please puff out your cheeks.",
            "Please stick out your tongue. I'm going to place a swab on your tongue. Please tell me what you taste.",
            "Please clench your teeth and I will feel the muscles on your face.",
            "Please keep your mouth open and don't let me shut it.",
            "Move your jaw, side to side.",
            "Please open your mouth and say aah so I can check your dention, alignment, and oral structures.",
            "Please cough for me as strong as you can.",
            "Please take a breath and say aaaa for me as long as you can.",
            "I'm going to place my fingers on your throat and feel as you swallow.",
            "Shrug your shoulders and please don't let me put them down.",
            "Please turn your head left and right so I can feel the muscles on your neck.",
            "Please open your mouth and stick out your tongue.",
            "Please move your tongue in a clockwise motion starting in the left corner of your lips."
        };
        }

            if (currentSim.GetComponent<EventManager>().Phase1Status == true || currentSim.GetComponent<EventManager>().Phase2Status == true)
            {
                for (int i = 0; i < result.Length; i++)
                {
                    UnityEngine.Debug.Log($"Similarity value for '{candidates[i]}': {result[i]}");
                }

                float maxSimilarity = Mathf.Max(result);
                int index = Array.IndexOf(result, maxSimilarity);

                if (maxSimilarity < 0.25f)
                {
                    Scorm.EventManager.InvokeNullEvent();
                }
                else
                {
                    if (currentSim.GetComponent<EventManager>().Phase1Status == true)
                    {
                        switch (index)
                        {
                            case 0:
                                Scorm.EventManager.InvokeIntroEvent();
                                break;
                            case 1:
                                Scorm.EventManager.InvokeConsentEvent();
                                break;
                            case 2:
                                Scorm.EventManager.InvokeNameEvent();
                                break;
                            case 3:
                                Scorm.EventManager.InvokeDobEvent();
                                break;
                            case 4:
                                Scorm.EventManager.InvokeAddyEvent();
                                break;
                            case 5:
                                Scorm.EventManager.InvokeDateEvent();
                                break;
                            case 6:
                                Scorm.EventManager.InvokeWhereEvent();
                                break;
                            case 7:
                                Scorm.EventManager.InvokeLunchEvent();
                                break;
                            case 8:
                                Scorm.EventManager.InvokeSwallowEvent();
                                break;
                            case 9:
                                Scorm.EventManager.InvokeOralMechStartEvent();
                                break;
                            default:
                                break;
                        }
                    }

                    else if (currentSim.GetComponent<EventManager>().Phase2Status == true)
                    {
                            switch (index)
                        {
                            case 0:
                                Scorm.EventManager.InvokeOMOneEvent();
                                break;
                            case 1:
                                Scorm.EventManager.InvokeOMTwoEvent();
                                break;
                            case 2:
                                Scorm.EventManager.InvokeOMThreeEvent();
                                break;
                            case 3:
                                Scorm.EventManager.InvokeOMFourEvent();
                                break;
                            case 4:
                                Scorm.EventManager.InvokeOMFiveEvent();
                                break;
                            case 5:
                                Scorm.EventManager.InvokeOMSixEvent();
                                break;
                            case 6:
                                Scorm.EventManager.InvokeOMSevenEvent();
                                break;
                            case 7:
                                Scorm.EventManager.InvokeOMEightEvent();
                                break;
                            case 8:
                                Scorm.EventManager.InvokeOMNineEvent();
                                break;
                            case 9:
                                Scorm.EventManager.InvokeOMTenEvent();
                                break;
                            case 10:
                                Scorm.EventManager.InvokeOMElevenEvent();
                                break;
                            case 11:
                                Scorm.EventManager.InvokeOMTwelveEvent();
                                break;
                            case 12:
                                Scorm.EventManager.InvokeOMThirteenEvent();
                                break;
                            case 13:
                                Scorm.EventManager.InvokeOMFourteenEvent();
                                break;
                            case 14:
                                Scorm.EventManager.InvokeOMFifteenEvent();
                                break;
                            case 15:
                                Scorm.EventManager.InvokeOMSixteenEvent();
                                break;
                            case 16:
                                Scorm.EventManager.InvokeOMSeventeenEvent();
                                break;
                            case 17:
                                Scorm.EventManager.InvokeOMEighteenEvent();
                                break;
                            case 18:
                                Scorm.EventManager.InvokeOMNineteenEvent();
                                break;
                            default:
                                break;
                        }
                    }
                }
                }
            }
        
    

    // Otherwise, handle the error
    void OnError(string error)
    {
        UnityEngine.Debug.LogError(error);
    }
}

    
