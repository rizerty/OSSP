using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;

[CustomEditor(typeof(PatientEventCreator))]
public class PatientEventTesterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        PatientEventCreator tester = (PatientEventCreator)target;

        if (GUILayout.Button("Generate Code"))
        {
            GenerateCodeAndWriteToFile(tester.patientEvents, tester.phaseTriggers);
            GenerateSpeechCodeAndWriteToFile(tester.patientEvents);
        }

    }

    private void GenerateSpeechCodeAndWriteToFile(PatientEvent[] patientEvents)
    {
        Dictionary<string, string> questionHints = new Dictionary<string, string>();

        foreach (var patientEvent in patientEvents)
        {
            questionHints.Add(patientEvent.QuestionID, patientEvent.QuestionHint);
        }

        // Generate script setup code
        string speechScriptSetupCode = GenerateSpeechScriptSetupCode();

        // Generate query code
        string queryCode = GenerateQueryCode(patientEvents);

        // Write code to file
        WriteSpeechCodeToFile(speechScriptSetupCode + "\n" + queryCode);
    }

    private string GenerateSpeechScriptSetupCode()
    {
        PatientEventCreator tester = (PatientEventCreator)target;

        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        builder.AppendLine("using System;");
        builder.AppendLine("using System.Diagnostics;");
        builder.AppendLine("using System.IO;");
        builder.AppendLine("using System.Collections;");
        builder.AppendLine("using HuggingFace.API;");
        builder.AppendLine("using TMPro;");
        builder.AppendLine("using UnityEngine;");
        builder.AppendLine("using UnityEngine.UI;");
        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("using Scorm;");
        }
        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("using Microphone = Estrada.Microphone;");
        }
        builder.AppendLine("public class CustomSpeechRecognition : MonoBehaviour");
        builder.AppendLine("{");
        builder.AppendLine("    [SerializeField] private Button startButton;");
        builder.AppendLine("    [SerializeField] private Button stopButton;");
        builder.AppendLine("    [SerializeField] private Button sendButton;");
        builder.AppendLine("    [SerializeField] private TextMeshProUGUI text;");
        builder.AppendLine();
        builder.AppendLine("    // Start microphone and connect it to AudioSource");
        builder.AppendLine("    const string deviceName = null;");
        builder.AppendLine("    const int length = 10;");
        builder.AppendLine("    const int frequency = 44100;");
        builder.AppendLine("    const bool loop = false;");
        builder.AppendLine();
        builder.AppendLine("    [SerializeField] private AudioClip clip;");
        builder.AppendLine("    private byte[] bytes;");
        builder.AppendLine("    private bool recording;");
        builder.AppendLine("    [SerializeField] private AudioSource audioSource;");
        builder.AppendLine();
        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("    private IEnumerator Start()");
            builder.AppendLine("    {");
            builder.AppendLine("        // Get permission");
            builder.AppendLine("        if (Microphone.RequiresPermission())");
            builder.AppendLine("        {");
            builder.AppendLine("            yield return Microphone.RequestPermission();");
            builder.AppendLine("            if (!Microphone.HasPermission())");
            builder.AppendLine("            {");
            builder.AppendLine("                UnityEngine.Debug.LogError(\"Permission to record a microphone is not granted\");");
            builder.AppendLine("                yield break;");
            builder.AppendLine("            }");
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        // Setting up our Start and Stop button");
            builder.AppendLine("        startButton.onClick.AddListener(StartRecording);");
            builder.AppendLine("        stopButton.onClick.AddListener(StopRecording);");
            builder.AppendLine("        sendButton.onClick.AddListener(Query);");
            builder.AppendLine();
            builder.AppendLine("    }");
        }
        else
        {
            builder.AppendLine("    private void Start()");
            builder.AppendLine("    {");
            builder.AppendLine("        // Setting up our Start and Stop button");
            builder.AppendLine("        startButton.onClick.AddListener(StartRecording);");
            builder.AppendLine("        stopButton.onClick.AddListener(StopRecording);");
            builder.AppendLine("        sendButton.onClick.AddListener(Query);");
            builder.AppendLine("    }");
        }
        builder.AppendLine();
        builder.AppendLine("void Awake()");
        builder.AppendLine("{");

        builder.AppendLine("GameObject startButtonGrab = GameObject.FindWithTag(\"Start\");");
        builder.AppendLine("if (startButtonGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    startButton = startButtonGrab.GetComponent<Button>();");
        builder.AppendLine("}");
        builder.AppendLine();
        builder.AppendLine("GameObject stopButtonGrab = GameObject.FindWithTag(\"Stop\");");
        builder.AppendLine("if (stopButtonGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    stopButton = stopButtonGrab.GetComponent<Button>();");
        builder.AppendLine("}");
        builder.AppendLine();
        builder.AppendLine("GameObject sendButtonGrab = GameObject.FindWithTag(\"Send\");");
        builder.AppendLine("if (sendButtonGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    sendButton = sendButtonGrab.GetComponent<Button>();");
        builder.AppendLine("}");
        builder.AppendLine();
        builder.AppendLine("GameObject bodyTextGrab = GameObject.FindWithTag(\"BodyText\");");
        builder.AppendLine("if (bodyTextGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    text = bodyTextGrab.GetComponent<TextMeshProUGUI>();");
        builder.AppendLine("}");
        builder.AppendLine();
        builder.AppendLine("GameObject audioSourceGrab = GameObject.FindWithTag(\"AudioNotif\");");
        builder.AppendLine("if (audioSourceGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    audioSource = audioSourceGrab.GetComponent<AudioSource>();");
        builder.AppendLine("}");
        builder.AppendLine("    }");
        builder.AppendLine("void Update()");
        builder.AppendLine("{");
        builder.AppendLine("    if (recording && Microphone.GetPosition(null) >= clip.samples)");
        builder.AppendLine("    {");
        builder.AppendLine("        StopRecording();");
        builder.AppendLine("    }");
        builder.AppendLine("}");
        builder.AppendLine();
        builder.AppendLine("void StartRecording()");
        builder.AppendLine("{");
        builder.AppendLine("    // AudioSource clip assignment");
        builder.AppendLine("    audioSource.clip = Microphone.Start(deviceName, loop, length, frequency);");
        builder.AppendLine();
        builder.AppendLine("    // Also assign to Clip field on this component");
        builder.AppendLine("    clip = audioSource.clip;");
        builder.AppendLine();
        builder.AppendLine("    text.color = Color.white;");
        builder.AppendLine("    text.text = \"Recording...\";");
        builder.AppendLine("    startButton.interactable = false;");
        builder.AppendLine("    stopButton.interactable = true;");
        builder.AppendLine("    recording = true;");
        builder.AppendLine("}");
        builder.AppendLine();
        builder.AppendLine("void StopRecording()");
        builder.AppendLine("{");
        builder.AppendLine("    var position = Microphone.GetPosition(null);");
        builder.AppendLine("    Microphone.End(null);");
        builder.AppendLine("    var samples = new float[position * clip.channels];");
        builder.AppendLine("    clip.GetData(samples, 0);");
        builder.AppendLine("    bytes = EncodeAsWAV(samples, clip.frequency, clip.channels);");
        builder.AppendLine("    recording = false;");
        builder.AppendLine("    //File.WriteAllBytes(Application.dataPath + \"/test.wav\", bytes); This saves a WAV file to the Assets folder");
        builder.AppendLine("    SendRecording();");
        builder.AppendLine("}");
        builder.AppendLine();
        builder.AppendLine("void SendRecording()");
        builder.AppendLine("{");
        builder.AppendLine("    text.color = Color.yellow;");
        builder.AppendLine("    text.text = \"Sending...\";");
        builder.AppendLine("    stopButton.interactable = false;");
        builder.AppendLine("    HuggingFaceAPI.AutomaticSpeechRecognition(bytes, response =>");
        builder.AppendLine("    {");
        builder.AppendLine("        text.color = Color.white;");
        builder.AppendLine("        text.text = response;");
        builder.AppendLine("        startButton.interactable = true;");
        builder.AppendLine("    }, error =>");
        builder.AppendLine("    {");
        builder.AppendLine("        text.color = Color.red;");
        builder.AppendLine("        text.text = \"Endpoints unavailable, please re-record audio.\";");
        builder.AppendLine("        startButton.interactable = true;");
        builder.AppendLine("    });");
        builder.AppendLine("}");
        builder.AppendLine();
        builder.AppendLine("byte[] EncodeAsWAV(float[] samples, int frequency, int channels)");
        builder.AppendLine("{");
        builder.AppendLine("    using (var memoryStream = new MemoryStream(44 + samples.Length * 2))");
        builder.AppendLine("    {");
        builder.AppendLine("        using (var writer = new BinaryWriter(memoryStream))");
        builder.AppendLine("        {");
        builder.AppendLine("            writer.Write(\"RIFF\".ToCharArray());");
        builder.AppendLine("            writer.Write(36 + samples.Length * 2);");
        builder.AppendLine("            writer.Write(\"WAVE\".ToCharArray());");
        builder.AppendLine("            writer.Write(\"fmt \".ToCharArray());");
        builder.AppendLine("            writer.Write(16);");
        builder.AppendLine("            writer.Write((ushort)1);");
        builder.AppendLine("            writer.Write((ushort)channels);");
        builder.AppendLine("            writer.Write(frequency);");
        builder.AppendLine("            writer.Write(frequency * channels * 2);");
        builder.AppendLine("            writer.Write((ushort)(channels * 2));");
        builder.AppendLine("            writer.Write((ushort)16);");
        builder.AppendLine("            writer.Write(\"data\".ToCharArray());");
        builder.AppendLine("            writer.Write(samples.Length * 2);");
        builder.AppendLine();
        builder.AppendLine("            foreach (var sample in samples)");
        builder.AppendLine("            {");
        builder.AppendLine("                writer.Write((short)(sample * short.MaxValue));");
        builder.AppendLine("            }");
        builder.AppendLine("        }");
        builder.AppendLine("        return memoryStream.ToArray();");
        builder.AppendLine("    }");
        builder.AppendLine("}");

        return builder.ToString();
    }

    private string GenerateQueryCode(PatientEvent[] patientEvents)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        PatientEventCreator tester = (PatientEventCreator)target;

        builder.AppendLine("void Query()");
        builder.AppendLine("{");
        builder.AppendLine("GameObject currentSim = GameObject.FindGameObjectWithTag(\"InterSource\");");
        builder.AppendLine("string inputText = text.text;");
        builder.AppendLine("string[] candidates = null;");

        for (int i = 1; i <= 10; i++)
        {
            if (i == 1)
            {
                builder.AppendLine($"    if (currentSim.GetComponent<CustomEventManager>().Phase{i}Status == true)");
            }
            else
            {
                builder.AppendLine($"    else if (currentSim.GetComponent<CustomEventManager>().Phase{i}Status == true)");
            }

            builder.AppendLine("    {");
            builder.AppendLine("        candidates = new string[] {");

            Phase phaseEnum = (Phase)(i - 1);  // Convert the loop index to the corresponding enum value
            foreach (var patientEvent in patientEvents)
            {
                if (patientEvent.PhaseNumber == phaseEnum)
                {
                    builder.AppendLine($"            \"{patientEvent.Question}\",");
                }
            }

            builder.AppendLine("        };");
            builder.AppendLine("    }");
        }

        builder.AppendLine("HuggingFaceAPI.SentenceSimilarity(inputText, OnSuccess, OnError, candidates);");
        builder.AppendLine("}");

        builder.AppendLine("void OnSuccess(float[] result)");
        builder.AppendLine("{");
        builder.AppendLine("GameObject currentSim = GameObject.FindGameObjectWithTag(\"InterSource\");");
        builder.AppendLine("string[] candidates = null;");


        for (int i = 1; i <= 10; i++)
        {
            if (i == 1)
            {
                builder.AppendLine($"    if (currentSim.GetComponent<CustomEventManager>().Phase{i}Status == true)");
            }
            else
            {
                builder.AppendLine($"    else if (currentSim.GetComponent<CustomEventManager>().Phase{i}Status == true)");
            }

            builder.AppendLine("    {");
            builder.AppendLine("        candidates = new string[] {");

            Phase phaseEnum = (Phase)(i - 1);  // Convert the loop index to the corresponding enum value
            foreach (var patientEvent in patientEvents)
            {
                if (patientEvent.PhaseNumber == phaseEnum)
                {
                    builder.AppendLine($"            \"{patientEvent.Question}\",");
                }
            }

            builder.AppendLine("        };");
            builder.AppendLine("    }");
        }

        builder.AppendLine("for (int i = 0; i < result.Length; i++)");
        builder.AppendLine("{");
        builder.AppendLine("UnityEngine.Debug.Log($\"Similarity value for '{candidates[i]}': {result[i]}\");");
        builder.AppendLine("}");

        builder.AppendLine("float maxSimilarity = Mathf.Max(result);");
        builder.AppendLine("int index = Array.IndexOf(result, maxSimilarity);");

        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("if (maxSimilarity < 0.25f)");
            builder.AppendLine("{");
            builder.AppendLine("    Scorm.CustomEventManager.InvokeNullEvent();");
            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");
        }
        else
        {
            builder.AppendLine("if (maxSimilarity < 0.25f)");
            builder.AppendLine("{");
            builder.AppendLine("    CustomEventManager.InvokeNullEvent();");
            builder.AppendLine("}");
            builder.AppendLine("else");
            builder.AppendLine("{");
        }

        for (int phase = 1; phase <= 10; phase++)
        {
            if (phase == 1)
            {
                builder.AppendLine($"        if (currentSim.GetComponent<CustomEventManager>().Phase{phase}Status == true)");
            }
            else
            {
                builder.AppendLine($"        else if (currentSim.GetComponent<CustomEventManager>().Phase{phase}Status == true)");
            }

            builder.AppendLine("        {");
            builder.AppendLine("            switch (index)");
            builder.AppendLine("            {");

            int caseIndex = 0;
            Phase phaseEnum = (Phase)(phase - 1);  // Convert the loop index to the corresponding enum value
            foreach (var patientEvent in patientEvents)
            {
                if (tester.scormAndEstradaActive)
                {
                    if (patientEvent.PhaseNumber == phaseEnum)
                    {
                        builder.AppendLine($"                case {caseIndex++}:");
                        builder.AppendLine($"                    Scorm.CustomEventManager.Invoke{patientEvent.QuestionID}Event();");
                        builder.AppendLine("                    break;");
                    }
                }
                else
                {
                    if (patientEvent.PhaseNumber == phaseEnum)
                    {
                        builder.AppendLine($"                case {caseIndex++}:");
                        builder.AppendLine($"                    CustomEventManager.Invoke{patientEvent.QuestionID}Event();");
                        builder.AppendLine("                    break;");
                    }
                }
            }

            builder.AppendLine("                default:");
            builder.AppendLine("                    break;");
            builder.AppendLine("            }");
            builder.AppendLine("        }");
        }


        builder.AppendLine("}");
        builder.AppendLine("}");
        builder.AppendLine("void OnError(string error)");
        builder.AppendLine("{");
        builder.AppendLine("UnityEngine.Debug.LogError(error);");
        builder.AppendLine("}");
        builder.AppendLine("}");

        return builder.ToString();
    }

    private void GenerateCodeAndWriteToFile(PatientEvent[] patientEvents, PhaseTrigger[] phaseTriggers)
    {
        Dictionary<string, string> questionHints = new Dictionary<string, string>();

        foreach (var patientEvent in patientEvents)
        {
            questionHints.Add(patientEvent.QuestionID, patientEvent.QuestionHint);
        }

        // Generate script setup code
        string scriptSetupCode = GenerateScriptSetupCode();

        // Generate dictionary code
        string dictionaryCode = GenerateDictionaryCode(questionHints);

        // Generate list code
        string listCode = GenerateListCode(patientEvents);

        // Generate SCORM setup code
        string scormSetupCode = GenerateSCORMSetupCode(patientEvents);

        //Generate SCORM preamble code
        string scormPreambleCode = GenerateSCORMPreambleCode();

        // Generate candidate event code
        string candidateEventCode = GenerateCandidateEventCode(patientEvents);

        //Generate SCORM to start bridge code
        string scormToStartBridgeCode = GenerateSCORMtoStartBridgeCode(phaseTriggers);

        // Generate Start func event management code
        string startEventCode = GenerateStartEventCode(patientEvents);

        // Generate event code
        string eventCode = GenerateEventCode(patientEvents);

        // Generate closing code
        string closingCode = GenerateClosingCode();

        // Write code to file
        WriteCodeToFile(scriptSetupCode + "\n" + dictionaryCode + "\n" + listCode + "\n" + candidateEventCode + "\n" + scormPreambleCode + "\n" + scormSetupCode + "\n" + scormToStartBridgeCode + "\n" + startEventCode + "\n" + eventCode + "\n" + closingCode);
    }

    private string GenerateScriptSetupCode()
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        PatientEventCreator tester = (PatientEventCreator)target;

        builder.AppendLine("using System;");
        builder.AppendLine("using System.Collections;");
        builder.AppendLine("using System.Collections.Generic;");
        builder.AppendLine("using System.Diagnostics;");
        builder.AppendLine("using System.Linq;");
        builder.AppendLine("using UnityEngine;");
        builder.AppendLine("using UnityEngine.UI;");
        builder.AppendLine("using UnityEngine.Video;");
        builder.AppendLine("using static System.Net.Mime.MediaTypeNames;");
        builder.AppendLine("using TMPro;");
        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("namespace Scorm");
            builder.AppendLine("{");
        }
        builder.AppendLine("public class CustomEventManager : MonoBehaviour");
        builder.AppendLine("{");
        builder.AppendLine("public TextMeshProUGUI logText;");
        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("private IScormService scormService;");
        }
        builder.AppendLine("public TextMeshProUGUI hintPanel;");
        builder.AppendLine("public UnityEngine.UI.Image imageToDisable;");
        builder.AppendLine("public AudioSource audioSource;");
        builder.AppendLine("public AudioClip audioClip;");
        builder.AppendLine("public VideoPlayer videoPlayer;");
        builder.AppendLine("public TextMeshPro promptText;");
        builder.AppendLine("public GameObject panelToClose;");

        return builder.ToString();
    }

    private string GenerateDictionaryCode(Dictionary<string, string> dictionary)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        builder.AppendLine("private Dictionary<string, string> questionHints = new Dictionary<string, string>()");
        builder.AppendLine("{");

        foreach (var kvp in dictionary)
        {
            builder.AppendLine($"   {{\"{kvp.Key}\", \"{kvp.Value}\"}},");
        }

        builder.AppendLine("};");

        builder.AppendLine("private List<string> askedQuestions = new List<string>();");
        builder.AppendLine("private List<string> Phase1 = new List<string>();");
        builder.AppendLine("private List<string> Phase2 = new List<string>();");
        builder.AppendLine("private List<string> Phase3 = new List<string>();");
        builder.AppendLine("private List<string> Phase4 = new List<string>();");
        builder.AppendLine("private List<string> Phase5 = new List<string>();");
        builder.AppendLine("private List<string> Phase6 = new List<string>();");
        builder.AppendLine("private List<string> Phase7 = new List<string>();");
        builder.AppendLine("private List<string> Phase8 = new List<string>();");
        builder.AppendLine("private List<string> Phase9 = new List<string>();");
        builder.AppendLine("private List<string> Phase10 = new List<string>();");

        builder.AppendLine("public bool Phase1Status = true;");
        for (int i = 2; i <= 10; i++)
        {
            builder.AppendLine($"public bool Phase{i}Status = false;");
        }



        return builder.ToString();
    }

    private string GenerateListCode(PatientEvent[] patientEvents)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        for (int i = 1; i <= 10; i++)
        {
            builder.AppendLine($"private List<(Func<List<string>, bool> condition, string hint)> phase{i}ConditionChecks = new List<(Func<List<string>, bool> condition, string hint)>()");
            builder.AppendLine("{");
            foreach (var patientEvent in patientEvents)
            {
                // Convert PhaseNumber to its corresponding integer value
                int phaseNumberValue = (int)patientEvent.PhaseNumber + 1; // +1 to match Phase1, Phase2, etc.

                // Check if the patientEvent belongs to the current phase (i)
                if (phaseNumberValue == i)
                {
                    switch (patientEvent.PromptCategory)
                    {
                        case PromptCategory.Asked:
                            builder.AppendLine($"((askedQs) => askedQs.Contains(\"{patientEvent.PromptTarget}\"), \"{patientEvent.QuestionHint}\"),");
                            break;
                        case PromptCategory.NotAsked:
                            builder.AppendLine($"((askedQs) => !askedQs.Contains(\"{patientEvent.PromptTarget}\"), \"{patientEvent.QuestionHint}\"),");
                            break;
                        case PromptCategory.Quantity:
                            builder.AppendLine($"((askedQs) => askedQs.Count == {patientEvent.PromptTarget}, \"{patientEvent.QuestionHint}\"),");
                            break;
                        default:
                            break;
                    }
                }
            }
            builder.AppendLine("};");
        }

        return builder.ToString();
    }


    private string GenerateCandidateEventCode(PatientEvent[] patientEvents)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        builder.AppendLine("public delegate void CandidateEvent();");

        builder.AppendLine($"public static event CandidateEvent NullEvent;");

        foreach (var patientEvent in patientEvents)
        {
            builder.AppendLine($"public static event CandidateEvent {patientEvent.QuestionID}Event;");
        }

        return builder.ToString();
    }

    private string GenerateSCORMPreambleCode()
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        PatientEventCreator tester = (PatientEventCreator)target;

        builder.AppendLine("[SerializeField] string videoFileName;");
        builder.AppendLine("void Awake()");
        builder.AppendLine("{");


        builder.AppendLine("GameObject hintPanelGrab = GameObject.FindWithTag(\"Hint\");");
        builder.AppendLine("if (hintPanelGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    hintPanel = hintPanelGrab.GetComponent<TextMeshProUGUI>();");
        builder.AppendLine("}");

        builder.AppendLine("GameObject imageToDisableGrab = GameObject.FindWithTag(\"ImgToHide\");");
        builder.AppendLine("if (imageToDisableGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    imageToDisable = imageToDisableGrab.GetComponent<UnityEngine.UI.Image>();");
        builder.AppendLine("}");

        builder.AppendLine("GameObject audioSourceGrab = GameObject.FindWithTag(\"AudioNotif\");");
        builder.AppendLine("if (audioSourceGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    audioSource = audioSourceGrab.GetComponent<AudioSource>();");
        builder.AppendLine("}");

        builder.AppendLine("audioClip = Resources.Load<AudioClip>(\"Ding\");");

        builder.AppendLine("GameObject videoPlayerGrab = GameObject.FindWithTag(\"Vid\");");
        builder.AppendLine("if (videoPlayerGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    videoPlayer = videoPlayerGrab.GetComponent<VideoPlayer>();");
        builder.AppendLine("}");

        builder.AppendLine("GameObject logTextGrab = GameObject.FindWithTag(\"Log\");");
        builder.AppendLine("if (logTextGrab != null)");
        builder.AppendLine("{");
        builder.AppendLine("    logText = logTextGrab.GetComponent<TextMeshProUGUI>();");
        builder.AppendLine("}");

        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("#if UNITY_EDITOR");
            builder.AppendLine("    scormService = new ScormPlayerPrefsService(); // PlayerPrefs implementation (for editor testing)");
            builder.AppendLine("#else");
            builder.AppendLine("    scormService = new ScormService(); // Real implementation of SCORM");
            builder.AppendLine("#endif");
            builder.AppendLine("    bool result = scormService.Initialize(Scorm.Version.Scorm_1_2); // Begins communication with the LMS");
            builder.AppendLine("if (result)");
            builder.AppendLine("{");
            builder.AppendLine("    scormService.SetMinScore(0); // Sets a min score of 0");
            builder.AppendLine("    scormService.SetMaxScore(10); // Sets a max score of 10");
            builder.AppendLine("    scormService.SetRawScore(0f); // Sets a score of 6.5");
        }
        return builder.ToString();
    }

    private string GenerateSCORMSetupCode(PatientEvent[] patientEvents)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        PatientEventCreator tester = (PatientEventCreator)target;

        if (tester.scormAndEstradaActive)
        {
            foreach (var patientEvent in patientEvents)
            {
                builder.AppendLine($"   scormService.SetValue(\"cmi.interactions.{patientEvent.SCORMID}.id\", \"{patientEvent.QuestionHint}\");");
                builder.AppendLine($"   scormService.SetValue(\"cmi.interactions.{patientEvent.SCORMID}.result\", \"wrong\");");
            }
        }

        return builder.ToString();
    }

    private string GenerateSCORMtoStartBridgeCode(PhaseTrigger[] phaseTriggers)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        PatientEventCreator tester = (PatientEventCreator)target;

        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("scormService.Commit(); // Commit the pending changes to LMS");
            builder.AppendLine("}");
        }

        builder.AppendLine("UnityEngine.Application.logMessageReceived += HandleLog;");
        builder.AppendLine("}");

        builder.AppendLine("void HandleLog(string logText, string stackTrace, LogType logType)");
        builder.AppendLine("{");
        builder.AppendLine("    UpdateLogText(logText, logType);");
        builder.AppendLine("}");

        builder.AppendLine("void UpdateLogText(string log, LogType logType)");
        builder.AppendLine("{");
        builder.AppendLine("    switch (logType)");
        builder.AppendLine("    {");
        builder.AppendLine("        case LogType.Error:");
        builder.AppendLine("        case LogType.Exception:");
        builder.AppendLine("        case LogType.Assert:");
        builder.AppendLine("            this.logText.text += $\"<color=red>{log}</color>\";");
        builder.AppendLine("            break;");
        builder.AppendLine("        case LogType.Warning:");
        builder.AppendLine("            this.logText.text += $\"<color=yellow>{log}</color>\";");
        builder.AppendLine("            break;");
        builder.AppendLine("        default:");
        builder.AppendLine("            this.logText.text += log;");
        builder.AppendLine("            break;");
        builder.AppendLine("    }");
        builder.AppendLine("}");

        builder.AppendLine("void Update()");
        builder.AppendLine("{");
        builder.AppendLine("    UpdateHint();");
        builder.AppendLine("");
        foreach (var trigger in phaseTriggers)
        {
            string condition = "";
            switch (trigger.triggerActions)
            {
                case TriggerAction.Asked:
                    condition = $"askedQuestions.Contains(\"{trigger.triggerTargets}\")";
                    break;
                case TriggerAction.NotAsked:
                    condition = $"!askedQuestions.Contains(\"{trigger.triggerTargets}\")";
                    break;
                case TriggerAction.Quantity:
                    condition = $"askedQuestions.Count == {trigger.triggerTargets}";
                    break;
            }

            string prereqCondition = "";
            if (trigger.phasePrereq != PhasePrereq.None)
            {
                int prereqPhaseNumber = (int)trigger.phasePrereq;
                prereqCondition = $" && Phase{prereqPhaseNumber}Status";
            }

            builder.AppendLine($"    if ({condition}{prereqCondition})");
            builder.AppendLine("    {");
            builder.AppendLine("        // Update status variables");

            // Set all phases to false
            for (int i = 1; i <= 10; i++)
            {
                builder.AppendLine($"        Phase{i}Status = false;");
            }

            // Set the new phase to true
            int newPhaseNumber = (int)trigger.phaseToActivate + 1;
            builder.AppendLine($"        Phase{newPhaseNumber}Status = true;");
            builder.AppendLine("    }");
        }
       
        builder.AppendLine("}");

        builder.AppendLine("public void QuestionAsked(string question)");
        builder.AppendLine("{");
        builder.AppendLine("    askedQuestions.Add(question);");
        builder.AppendLine("    UpdateHint();");
        builder.AppendLine("}");
        builder.AppendLine("");

        for (int i = 1; i <= 10; i++)
        {
            builder.AppendLine($"public int GetPhase{i}QuestionCount()");
            builder.AppendLine("{");
            builder.AppendLine($"    int count = Phase{i}.Count;");
            builder.AppendLine($"    UnityEngine.Debug.Log(\"Phase{i} Question Count: \" + count);");
            builder.AppendLine("    return count;");
            builder.AppendLine("}");
            builder.AppendLine();
        }

        builder.AppendLine("public void UpdateHint()");
        builder.AppendLine("{");
        builder.AppendLine("    string hint = \"Hint: \";");

        builder.AppendLine("List<(Func<List<string>, bool> condition, string hint)> conditionChecks = null;");
        builder.AppendLine("if (Phase1Status)");
        builder.AppendLine("{");
        builder.AppendLine("    conditionChecks = phase1ConditionChecks;");
        builder.AppendLine("}");
        for (int i = 2; i <= 10; i++)
        {
            builder.AppendLine($"else if (Phase{i}Status)");
            builder.AppendLine("{");
            builder.AppendLine($"    conditionChecks = phase{i}ConditionChecks;");
            builder.AppendLine("}");
        }
        builder.AppendLine("");

        builder.AppendLine("");
        builder.AppendLine("    foreach (var (condition, hintMsg) in conditionChecks)");
        builder.AppendLine("    {");
        builder.AppendLine("        if (condition(askedQuestions))");
        builder.AppendLine("        {");
        builder.AppendLine("            hint += hintMsg;");
        builder.AppendLine("            hintPanel.text = hint;");
        builder.AppendLine("            return;");
        builder.AppendLine("        }");
        builder.AppendLine("    }");
        builder.AppendLine("    hintPanel.text = hint;");
        builder.AppendLine("}");

        builder.AppendLine("void Start()");
        builder.AppendLine("{");
        builder.AppendLine("    audioSource.playOnAwake = false;");


        return builder.ToString();
    }

    private string GenerateStartEventCode(PatientEvent[] patientEvents)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        foreach (var patientEvent in patientEvents)
        {
            builder.AppendLine($"   CustomEventManager.{patientEvent.QuestionID}Event += On{patientEvent.QuestionID};");
        }
        builder.AppendLine("}");
        builder.AppendLine("public void PlayAudio()");
        builder.AppendLine("{");
        builder.AppendLine("    if (audioSource != null && audioClip != null)");
        builder.AppendLine("    {");
        builder.AppendLine("        audioSource.Play(); // Play the assigned audio clip");
        builder.AppendLine("    }");
        builder.AppendLine("    else");
        builder.AppendLine("    {");
        builder.AppendLine("        UnityEngine.Debug.LogWarning(\"Audio clip or AudioSource not set!\");");
        builder.AppendLine("    }");
        builder.AppendLine("}");

        builder.AppendLine("public void PlayVideo(string videoFileName)");
        builder.AppendLine("{");
        builder.AppendLine("    if (imageToDisable != null)");
        builder.AppendLine("    {");
        builder.AppendLine("        imageToDisable.enabled = false; // Disabling the specified UI image");
        builder.AppendLine("    }");
        builder.AppendLine("");
        builder.AppendLine("    if (videoPlayer)");
        builder.AppendLine("    {");
        builder.AppendLine("        string videoPath = System.IO.Path.Combine(UnityEngine.Application.streamingAssetsPath, videoFileName);");
        builder.AppendLine("");
        builder.AppendLine("        UnityEngine.Debug.Log(videoPath);");
        builder.AppendLine("");
        builder.AppendLine("        videoPlayer.url = videoPath;");
        builder.AppendLine("");
        builder.AppendLine("        videoPlayer.Play();");
        builder.AppendLine("    }");
        builder.AppendLine("}");
        builder.AppendLine("public void LoadVideo(string url)");
        builder.AppendLine("{");
        builder.AppendLine("    if (imageToDisable != null)");
        builder.AppendLine("    {");
        builder.AppendLine("        imageToDisable.enabled = false; // Disabling the specified UI image");
        builder.AppendLine("    }");
        builder.AppendLine("");
        builder.AppendLine("    if (videoPlayer != null)");
        builder.AppendLine("    {");
        builder.AppendLine("        videoPlayer.Stop();");
        builder.AppendLine("");
        builder.AppendLine("        videoPlayer.url = url;");
        builder.AppendLine("        videoPlayer.Prepare();");
        builder.AppendLine("");
        builder.AppendLine("        videoPlayer.Play();");
        builder.AppendLine("    }");
        builder.AppendLine("}");

        return builder.ToString();
    }

    private string GenerateEventCode(PatientEvent[] patientEvents)
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        PatientEventCreator tester = (PatientEventCreator)target;

        
            foreach (var patientEvent in patientEvents)
        {
            builder.AppendLine($"public static void Invoke{patientEvent.QuestionID}Event()");
            builder.AppendLine("   {");
            builder.AppendLine($"   {patientEvent.QuestionID}Event?.Invoke();");
            builder.AppendLine("   }");
            builder.AppendLine($"void On{patientEvent.QuestionID}()");
            builder.AppendLine("   {");
           


            builder.AppendLine($"    Phase{(int)patientEvent.PhaseNumber + 1}.Add(\"{patientEvent.QuestionID}\");");

            for (int i = 1; i <= 10; i++)
            {
                builder.AppendLine($"if (Phase{i}Status == true)");
                builder.AppendLine("{");
                builder.AppendLine($"    GetPhase{i}QuestionCount();");
                builder.AppendLine("}");
            }

            if (tester.scormAndEstradaActive)
            {
                builder.AppendLine($"scormService.SetValue(\"cmi.interactions.{patientEvent.SCORMID}.result\", \"correct\");");
            }
            builder.AppendLine("   PlayAudio();");
            builder.AppendLine($"   PlayVideo(\"{patientEvent.FileName}\");");
            if (tester.scormAndEstradaActive)
            {
                builder.AppendLine("   float baseScore = scormService.GetRawScore();");
                builder.AppendLine($"   float score = baseScore + {patientEvent.ScormScore};");
                builder.AppendLine("   scormService.SetRawScore(score);");
                builder.AppendLine("   scormService.Commit();");
            }
            builder.AppendLine($"   QuestionAsked(\"{patientEvent.QuestionID}\");");
            builder.AppendLine("   }");
        }

        // Generate InvokeNullEvent method
        builder.AppendLine("public static void InvokeNullEvent()");
        builder.AppendLine("{");
        builder.AppendLine("    NullEvent?.Invoke();");
        builder.AppendLine("}");
        builder.AppendLine();

        // Generate OnNull method
        builder.AppendLine("void OnNull()");
        builder.AppendLine("{");
        builder.AppendLine("    PlayAudio();");
        builder.AppendLine("    PlayVideo(\"Null.mp4\");");
        builder.AppendLine("}");
        return builder.ToString();
    }

    private string GenerateClosingCode()
    {
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        PatientEventCreator tester = (PatientEventCreator)target;

        if (tester.scormAndEstradaActive)
        {
            builder.AppendLine("}");
        }
        builder.AppendLine("}");

        return builder.ToString();
    }

    private void WriteCodeToFile(string code)
    {
        string filePath = UnityEngine.Application.dataPath + "/GeneratedCode/CustomEventManager.cs"; // Path to the file
        string directoryPath = Path.GetDirectoryName(filePath);

        // Create the directory if it doesn't exist
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        // Write code to the file
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.Write(code);
        }

        UnityEngine.Debug.Log("Code generated and written to file: " + filePath);
    }

    private void WriteSpeechCodeToFile(string speechCode)
    {
        string filePath = UnityEngine.Application.dataPath + "/GeneratedCode/CustomSpeechRecognition.cs"; // Path to the file
        string directoryPath = Path.GetDirectoryName(filePath);

        // Create the directory if it doesn't exist
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        // Write code to the file
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            writer.Write(speechCode);
        }

        UnityEngine.Debug.Log("Code generated and written to file: " + filePath);
    }
}