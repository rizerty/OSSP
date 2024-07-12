using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using static System.Net.Mime.MediaTypeNames;
using TMPro;
using UnityEngine.SceneManagement;

namespace Scorm
{
    public class EventManager : MonoBehaviour
    {
        public TextMeshProUGUI logText;

        private IScormService scormService;

        public TextMeshProUGUI hintPanel; // Reference to the UI text panel where the hint will be displayed

        //Establish prompts to scaffold student learning
        private Dictionary<string, string> questionHints = new Dictionary<string, string>()
        {
        {"Intro", "You should introduce yourself"},
        {"Consent", "You should ask for consent to question patient further"},
        // Add more questions and hints as needed
        };

        private List<string> askedQuestions = new List<string>(); // Keep track of questions asked by the user

        private List<string> Phase1 = new List<string>(); //Test for question categorization
        private List<string> Phase2 = new List<string>(); //Test for question categorization

        //Associating prompts with conditions so they are shown when appropriate
        private List<(Func<List<string>, bool> condition, string hint)> phase1ConditionChecks = new List<(Func<List<string>, bool> condition, string hint)>()
{
        // Example conditions
        ((askedQs) => !askedQs.Contains("Intro"), "You should always introduce yourself to a patient when you enter a room. \n\nThis patient is expecting a speech language pathologist and so you should mention that you are one in your intro sentence."),
        ((askedQs) => askedQs.Count == 2, "\n\nTime to ask Sam some questions. \n\nHis case history is viewable through the side buttons and will reveal that he has a bad cough and trouble swallowing. \n\nHere are some things that you can ask him about to gauge his current state: \n\nWhere he is right now \nWhen his birthday was \n What his full name is \nWhere he lives \nWhat day/month/year is it today \nIs swallowing hard"),
        ((askedQs) => !askedQs.Contains("Consent"), "Asking consent before further questioning is always a good idea."),
        // Add more condition-checking delegates and hints as needed
        };

        private List<(Func<List<string>, bool> condition, string hint)> phase2ConditionChecks = new List<(Func<List<string>, bool> condition, string hint)>()
        {
            ((askedQs) => !askedQs.Contains("OMOne"), "Ask Sam if you can observe his FACE at rest. Note observations."),
            ((askedQs) => askedQs.Contains("OMOne") && !askedQs.Contains("OMTwo"), "Ask Sam if you can observe his LIPS at rest. Note observations."),
            ((askedQs) => askedQs.Contains("OMTwo") && !askedQs.Contains("OMThree"), "Ask Sam if you can observe his JAW at rest. Note observations."),
            ((askedQs) => askedQs.Contains("OMThree") && !askedQs.Contains("OMFour"), "Ask Sam is he can smile big for you. Note observations."),
            ((askedQs) => askedQs.Contains("OMFour") && !askedQs.Contains("OMFive"), "Ask Sam to pucker his lips and tell him that you will use a tongue depressor to apply resistance."),
            ((askedQs) => askedQs.Contains("OMFive") && !askedQs.Contains("OMSix"), "Ask Sam to alternate between puckering his lips and smiling. Like 'oo ee oo ee'."),
            ((askedQs) => askedQs.Contains("OMSix") && !askedQs.Contains("OMSeven"), "Ask Sam to puff out his cheeks and tell him that you will apply resistance to each side."),
            ((askedQs) => askedQs.Contains("OMSeven") && !askedQs.Contains("OMEight"), "Ask Sam to please stick out his tongue and tell him that you will be placing a swab on his tongue so he can tell you what he tastes."),
            ((askedQs) => askedQs.Contains("OMEight") && !askedQs.Contains("OMNine"), "Ask Sam to clench his teeth so that you can feel the muscles on his face."),
            ((askedQs) => askedQs.Contains("OMNine") && !askedQs.Contains("OMTen"), "Ask Sam to keep his mouth open and not to let you shut it."),
            ((askedQs) => askedQs.Contains("OMTen") && !askedQs.Contains("OMEleven"), "Ask Sam to move his jaw side to side."),
            ((askedQs) => askedQs.Contains("OMEleven") && !askedQs.Contains("OMTwelve"), "Ask Sam to open his mouth so that you can check his dention, alignment, and oral structures."),
            ((askedQs) => askedQs.Contains("OMTwelve") && !askedQs.Contains("OMThirteen"), "Ask Sam to cough for you as strong as he can."),
            ((askedQs) => askedQs.Contains("OMThirteen") && !askedQs.Contains("OMFourteen"), "Ask Sam to take a breath and say the vowel 'Aaa'."),
            ((askedQs) => askedQs.Contains("OMFourteen") && !askedQs.Contains("OMFifteen"), "Tell Sam that you will place your fingers on his throat to feel as he swallows."),
            ((askedQs) => askedQs.Contains("OMFifteen") && !askedQs.Contains("OMSixteen"), "Ask Sam to shrug his shoulders and resist while you push down."),
            ((askedQs) => askedQs.Contains("OMSixteen") && !askedQs.Contains("OMSeventeen"), "Ask Sam to turn his head left and right to feel the muscles on his neck."),
            ((askedQs) => askedQs.Contains("OMSeventeen") && !askedQs.Contains("OMEighteen"), "Ask Sam to open his mouth and stick out his tongue."),
            ((askedQs) => askedQs.Contains("OMEighteen") && !askedQs.Contains("OMNineteen"), "Ask Sam to move his tongue in a clockwise motion, starting at the left corner of his lips."),
            

        };

        public bool Phase1Status = true;
        public bool Phase2Status = false;


        public UnityEngine.UI.Image imageToDisable;
        public AudioSource audioSource;
        public AudioClip audioClip;
        public VideoPlayer videoPlayer;
        public VideoPlayer vitalVideoPlayer;
        public TextMeshPro promptText;
        [SerializeField] private TextMeshProUGUI bodyText;
        public GameObject panelToClose;
        public Button vitalNext;

        private int clickCount = 0;

        public static event CandidateEvent IntroEvent;
        public static event CandidateEvent ConsentEvent;
        public static event CandidateEvent NameEvent;
        public static event CandidateEvent DobEvent;
        public static event CandidateEvent AddyEvent;
        public static event CandidateEvent DateEvent;
        public static event CandidateEvent WhereEvent;
        public static event CandidateEvent LunchEvent;
        public static event CandidateEvent SwallowEvent;
        public static event CandidateEvent OralMechStartEvent;
        public static event CandidateEvent NullEvent;
        public static event CandidateEvent OMOneEvent;
        public static event CandidateEvent OMTwoEvent;
        public static event CandidateEvent OMThreeEvent;
        public static event CandidateEvent OMFourEvent;
        public static event CandidateEvent OMFiveEvent;
        public static event CandidateEvent OMSixEvent;
        public static event CandidateEvent OMSevenEvent;
        public static event CandidateEvent OMEightEvent;
        public static event CandidateEvent OMNineEvent;
        public static event CandidateEvent OMTenEvent;
        public static event CandidateEvent OMElevenEvent;
        public static event CandidateEvent OMTwelveEvent;
        public static event CandidateEvent OMThirteenEvent;
        public static event CandidateEvent OMFourteenEvent;
        public static event CandidateEvent OMFifteenEvent;
        public static event CandidateEvent OMSixteenEvent;
        public static event CandidateEvent OMSeventeenEvent;
        public static event CandidateEvent OMEighteenEvent;
        public static event CandidateEvent OMNineteenEvent;


        public delegate void CandidateEvent();

        [SerializeField] string videoFileName;

        void CheckActiveScene()
        {
            if (SceneManager.GetActiveScene().name == "Vitals_1")
            {
                VitalsVideo("Jeff - Scene 1.mp4", "Baseline - Vitals.mp4");
            }
        }

        void Awake()
        {
#if UNITY_EDITOR
            scormService = new ScormPlayerPrefsService(); // PlayerPrefs implementation (for editor testing)
#else
            scormService = new ScormService(); // Real implementation of SCORM
#endif

            if (vitalNext != null)
            {
                // Add the OnButtonClick method to the button's onClick event
                vitalNext.onClick.AddListener(OnVitalNextClick);
            }

            bool result = scormService.Initialize(Scorm.Version.Scorm_1_2); // Begins communication with the LMS
            if (result)
            {

                scormService.SetMinScore(0); // Sets a min score of 0
                scormService.SetMaxScore(10); // Sets a max score of 10
                scormService.SetRawScore(0f); // Sets a score of 6.5

                // setting sub-objectives within SCORM and setting them to 'wrong' to signify they have not been fulfilled yet
                scormService.SetValue("cmi.interactions.0.id", "Did student introduce their self?");
                scormService.SetValue("cmi.interactions.0.result", "wrong");
                scormService.SetValue("cmi.interactions.1.id", "Did student ask consent for further questioning?");
                scormService.SetValue("cmi.interactions.1.result", "wrong");
                scormService.SetValue("cmi.interactions.2.id", "Did student ask Sam's name?");
                scormService.SetValue("cmi.interactions.2.result", "wrong");
                scormService.SetValue("cmi.interactions.3.id", "Did student ask Sam's birthday?");
                scormService.SetValue("cmi.interactions.3.result", "wrong");
                scormService.SetValue("cmi.interactions.4.id", "Did student ask Sam's address?");
                scormService.SetValue("cmi.interactions.4.result", "wrong");
                scormService.SetValue("cmi.interactions.5.id", "Did student ask today's date?");
                scormService.SetValue("cmi.interactions.5.result", "wrong");
                scormService.SetValue("cmi.interactions.6.id", "Did student ask where we are?");
                scormService.SetValue("cmi.interactions.6.result", "wrong");
                scormService.SetValue("cmi.interactions.7.id", "Did student ask what Sam had for lunch?");
                scormService.SetValue("cmi.interactions.7.result", "wrong");
                scormService.SetValue("cmi.interactions.8.id", "Did student ask if Sam has trouble swallowing?");
                scormService.SetValue("cmi.interactions.8.result", "wrong");
                scormService.SetValue("cmi.interactions.9.id", "Did student ask permission to begin oral mech exam?");
                scormService.SetValue("cmi.interactions.9.result", "wrong");

                scormService.SetValue("cmi.interactions.10.id", "Can I observe your face at rest?");
                scormService.SetValue("cmi.interactions.10.result", "wrong");

                scormService.SetValue("cmi.interactions.11.id", "Can I observe your lips at rest?");
                scormService.SetValue("cmi.interactions.11.result", "wrong");

                scormService.SetValue("cmi.interactions.12.id", "Can I observe your jaw at rest?");
                scormService.SetValue("cmi.interactions.12.result", "wrong");

                scormService.SetValue("cmi.interactions.13.id", "Please smile big.");
                scormService.SetValue("cmi.interactions.13.result", "wrong");

                scormService.SetValue("cmi.interactions.14.id", "Please pucker your lips like you are kissing.");
                scormService.SetValue("cmi.interactions.14.result", "wrong");

                scormService.SetValue("cmi.interactions.15.id", "Please alternate puckering your lips and smiling. Like oo ee oo ee.");
                scormService.SetValue("cmi.interactions.15.result", "wrong");

                scormService.SetValue("cmi.interactions.16.id", "Please puff out your cheeks.");
                scormService.SetValue("cmi.interactions.16.result", "wrong");

                scormService.SetValue("cmi.interactions.17.id", "Please stick out your tongue. I'm going to place a swab on your tongue. Please tell me what you taste.");
                scormService.SetValue("cmi.interactions.17.result", "wrong");

                scormService.SetValue("cmi.interactions.18.id", "Please clench your teeth and I will feel the muscles on your face.");
                scormService.SetValue("cmi.interactions.18.result", "wrong");

                scormService.SetValue("cmi.interactions.19.id", "Please keep your mouth open and don't let me shut it.");
                scormService.SetValue("cmi.interactions.19.result", "wrong");

                scormService.SetValue("cmi.interactions.20.id", "Move your jaw, side to side.");
                scormService.SetValue("cmi.interactions.20.result", "wrong");

                scormService.SetValue("cmi.interactions.21.id", "Please open your mouth and say aah so I can check your dentition, alignment, and oral structures.");
                scormService.SetValue("cmi.interactions.21.result", "wrong");

                scormService.SetValue("cmi.interactions.22.id", "Please cough for me as strong as you can.");
                scormService.SetValue("cmi.interactions.22.result", "wrong");

                scormService.SetValue("cmi.interactions.23.id", "Please take a breath and say aaaa for me as long as you can.");
                scormService.SetValue("cmi.interactions.23.result", "wrong");

                scormService.SetValue("cmi.interactions.24.id", "I'm going to place my fingers on your throat and feel as you swallow.");
                scormService.SetValue("cmi.interactions.24.result", "wrong");

                scormService.SetValue("cmi.interactions.25.id", "Shrug your shoulders and please don't let me put them down.");
                scormService.SetValue("cmi.interactions.25.result", "wrong");

                scormService.SetValue("cmi.interactions.26.id", "Please turn your head left and right so I can feel the muscles on your neck.");
                scormService.SetValue("cmi.interactions.26.result", "wrong");

                scormService.SetValue("cmi.interactions.27.id", "Please open your mouth and stick out your tongue.");
                scormService.SetValue("cmi.interactions.27.result", "wrong");

                scormService.SetValue("cmi.interactions.28.id", "Please move your tongue in a clockwise motion starting in the left corner of your lips.");
                scormService.SetValue("cmi.interactions.28.result", "wrong");


                scormService.Commit(); // Commit the pending changes to LMS

            }

            UnityEngine.Application.logMessageReceived += HandleLog;
        }

        void HandleLog(string logText, string stackTrace, LogType logType)
        {
            // Append log to TMP text object
            UpdateLogText($"{logText}\n", logType);
        }


        void UpdateLogText(string log, LogType logType)
        {
            // You can customize the formatting based on logType if needed
            switch (logType)
            {
                case LogType.Error:
                case LogType.Exception:
                case LogType.Assert:
                    this.logText.text += $"<color=red>{log}</color>";
                    break;
                case LogType.Warning:
                    this.logText.text += $"<color=yellow>{log}</color>";
                    break;
                default:
                    this.logText.text += log;
                    break;
            }
        }

        void Update()
        {
            // Check for conditions and display the appropriate prompt
            UpdateHint();

            // Debug SCORM finish
            if (Input.GetKeyDown(KeyCode.W))
            {
                scormService.Finish();
            }

            if (askedQuestions.Contains("OralMechStart") && Phase1Status)
            {
                // Update status variables
                Phase1Status = false;
                Phase2Status = true;
                
            }
        }

        // Call this method when a question is asked by the user
        public void QuestionAsked(string question)
        {
            askedQuestions.Add(question);
            UpdateHint();
            panelToClose.SetActive(true);
        }

        public int GetPhase1QuestionCount()
        {
            int count = Phase1.Count;
            UnityEngine.Debug.Log("Phase1 Question Count: " + count);
            return count;
        }

        public int GetPhase2QuestionCount()
        {
            int count = Phase2.Count;
            UnityEngine.Debug.Log("Phase2 Question Count: " + count);
            return count;
        }

        public void UpdateHint()
        {
            string hint = "";
            List<(Func<List<string>, bool> condition, string hint)> conditionChecks = null;

            if (Phase1Status)
            {
                conditionChecks = phase1ConditionChecks;
            }
            else if (Phase2Status)
            {
                conditionChecks = phase2ConditionChecks;
            }
            

            if (conditionChecks == null)
            {
                // Handle case where no phase status is true
                return;
            }

            // Check conditions and set hint accordingly
            foreach (var (condition, hintMsg) in conditionChecks)
            {
                if (condition(askedQuestions))
                {
                    hint += hintMsg;
                    hintPanel.text = hint;
                    return; // Exit loop after finding the first condition that evaluates to true
                }
            }

            // Update the UI text panel with the hint
            hintPanel.text = hint;
        }



        public void ClosePanel()
        {
            // Deactivate the parent panel when the button is clicked
            panelToClose.SetActive(false);
        }

        public void OpenPanel()
        {
            // Deactivate the parent panel when the button is clicked
            panelToClose.SetActive(true);
        }

        // Start is called before the first frame update
        void Start()
        {
            CheckActiveScene();

            audioSource.playOnAwake = false; // Ensure the audio doesn't play on awake
                                             // Next we identify every event that could happen
            EventManager.IntroEvent += OnIntro;
            EventManager.ConsentEvent += OnAskConsent;
            EventManager.NameEvent += OnAskName;
            EventManager.DobEvent += OnAskDob;
            EventManager.AddyEvent += OnAskAddy;
            EventManager.DateEvent += OnAskDate;
            EventManager.WhereEvent += OnAskWhere;
            EventManager.LunchEvent += OnAskLunch;
            EventManager.SwallowEvent += OnAskSwallow;
            EventManager.OralMechStartEvent += OnOralMechStart;
            EventManager.NullEvent += OnNull;
            EventManager.OMOneEvent += OnOMOne;
            EventManager.OMTwoEvent += OnOMTwo;
            EventManager.OMThreeEvent += OnOMThree;
            EventManager.OMFourEvent += OnOMFour;
            EventManager.OMFiveEvent += OnOMFive;
            EventManager.OMSixEvent += OnOMSix;
            EventManager.OMSevenEvent += OnOMSeven;
            EventManager.OMEightEvent += OnOMEight;
            EventManager.OMNineEvent += OnOMNine;
            EventManager.OMTenEvent += OnOMTen;
            EventManager.OMElevenEvent += OnOMEleven;
            EventManager.OMTwelveEvent += OnOMTwelve;
            EventManager.OMThirteenEvent += OnOMThirteen;
            EventManager.OMFourteenEvent += OnOMFourteen;
            EventManager.OMFifteenEvent += OnOMFifteen;
            EventManager.OMSixteenEvent += OnOMSixteen;
            EventManager.OMSeventeenEvent += OnOMSeventeen;
            EventManager.OMEighteenEvent += OnOMEighteen;
            EventManager.OMNineteenEvent += OnOMNineteen;

        }

        public void PlayAudio()
        {
            if (audioSource != null && audioClip != null)
            {
                audioSource.Play(); // Play the assigned audio clip
            }
            else
            {
                UnityEngine.Debug.LogWarning("Audio clip or AudioSource not set!");
            }
        }

        public void PlayVideo(string videoFileName)
        {
            if (imageToDisable != null)
            {
                imageToDisable.enabled = false; // Disabling the specified UI image
            }

            if (videoPlayer)
            {
                string videoPath = System.IO.Path.Combine(UnityEngine.Application.streamingAssetsPath, videoFileName);

                UnityEngine.Debug.Log(videoPath);

                videoPlayer.url = videoPath;

                videoPlayer.Play();
            }
        }

        public void RollTape()
        {
            if (videoPlayer != null)
            {
                videoPlayer.Stop();
                videoPlayer.Play();
            }
        }

        private void OnVitalNextClick()
        {
            clickCount++;

            switch (clickCount)
            {
                case 1:
                    VitalPhase1();
                    break;
                case 2:
                    VitalPhase2();
                    break;
                case 3:
                    VitalPhase3();
                    // Reset the click count after VitalPhase3 to start over
                    clickCount = 0;
                    break;
                default:
                    // This should not be reached but added for safety
                    clickCount = 0;
                    break;
            }
        }

        public void PlayVitalVideo(string vitalVideoFileName)
        {
            if (vitalVideoPlayer)
            {
                string vitalVideoPath = System.IO.Path.Combine(UnityEngine.Application.streamingAssetsPath, vitalVideoFileName);

                UnityEngine.Debug.Log(vitalVideoPath);

                vitalVideoPlayer.url = vitalVideoPath;

                vitalVideoPlayer.Play();
            }
        }

        public void VitalPhase1()
        {
            VitalsVideo("Jeff - Scene 2.mp4", "Slide 3 - Vitals.mp4");
            bodyText.color = Color.white;
            bodyText.text = "Observe the patients reaction to eating a cookie and changes in their vitals. \nClick the button again when you are ready to move time forward 45 minutes.";
        }

        public void VitalPhase2()
        {
            VitalsVideo("Jeff - Scene 3.mp4", "Baseline - Vitals.mp4");
            bodyText.color = Color.white;
            bodyText.text = "Observe the patient at rest after time elapsed. \n\nClick the button again when you are ready to speak to the patient.";
        }

        public void VitalPhase3()
        {
            vitalNext.onClick.RemoveListener(OnVitalNextClick);
            SceneManager.LoadScene("SamGreene");
        }

        // This portion disables the resting image, loads the video appropriate to a chosen event, and then plays once
        //public void ChangeVideoClipAndPlay(VideoClip newClip)
        //{
        //    if (imageToDisable != null)
        //    {
        //        imageToDisable.enabled = false; // Disabling the specified UI image
        //    }

        //    if (videoPlayer != null)
        //    {
        //        videoPlayer.Stop(); // Stop the video player if it's playing any video

        //        videoPlayer.clip = newClip; // Change the video clip to the specified clip
        //        videoPlayer.Play(); // Play the video once
        //    }
        //    else
        //    {
        //        UnityEngine.Debug.LogWarning("VideoPlayer component is not assigned!");
        //    }
        //}

        //WebGL compatible replacement for the above method
        public void LoadVideo(string url)
        {
            if (imageToDisable != null)
            {
                imageToDisable.enabled = false; // Disabling the specified UI image
            }

            if (videoPlayer != null)
            {
                videoPlayer.Stop();

                videoPlayer.url = url;
                videoPlayer.Prepare();

                videoPlayer.Play();
            }

        }

        public void VitalsVideo(string videoFileName1, string videoFileName2)
        {
            PlayVideo(videoFileName1);
            PlayVitalVideo(videoFileName2);
        }


        //After identifying closest match, what should we do?
        public static void InvokeIntroEvent()
        {

            IntroEvent?.Invoke();

        }

        void OnIntro()
        {
            //these logs are load-bearing, for some unknowable reason, do NOT remove
            if (scormService == null || hintPanel == null || panelToClose == null)
            {
                if (scormService == null)
                    UnityEngine.Debug.LogError("scormService is null in OnIntro");
                if (hintPanel == null)
                    UnityEngine.Debug.LogError("hintPanel is null in OnIntro");
                if (panelToClose == null)
                    UnityEngine.Debug.LogError("panelToClose is null in OnIntro");
                return;
            }
            //these logs are load-bearing, for some unknowable reason, do NOT remove

            scormService.SetValue("cmi.interactions.0.result", "correct");
            PlayAudio();

            //PlayVideo("Name.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);

            scormService.Commit();
            QuestionAsked("Intro");
            Phase1.Add("Intro");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
            

        }

        public static void InvokeConsentEvent()
        {

            ConsentEvent?.Invoke();

        }

        void OnAskConsent()
        {
            //these logs are load-bearing, for some unknowable reason, do NOT remove
            if (scormService == null || hintPanel == null || panelToClose == null)
            {
                if (scormService == null)
                    UnityEngine.Debug.LogError("scormService is null in OnConsent");
                if (hintPanel == null)
                    UnityEngine.Debug.LogError("hintPanel is null in OnConsent");
                if (panelToClose == null)
                    UnityEngine.Debug.LogError("panelToClose is null in OnConsent");
                return;
            }
            //these logs are load-bearing, for some unknowable reason, do NOT remove

            scormService.SetValue("cmi.interactions.1.result", "correct");
            PlayAudio();

            //PlayVideo("Name.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);

            scormService.Commit();
            QuestionAsked("Consent");

            
            Phase1.Add("Consent");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
            

        }

        public static void InvokeNameEvent()
        {

            NameEvent?.Invoke();

        }

        void OnAskName()
        {
            scormService.SetValue("cmi.interactions.2.result", "correct");
            PlayAudio();
            //ChangeVideoClipAndPlay(nameClip);
            PlayVideo("Name.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);

            scormService.Commit();

            QuestionAsked("Name");
            Phase1.Add("Name");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
           

        }

        public static void InvokeDobEvent()
        {
            DobEvent?.Invoke();

        }

        void OnAskDob()
        {
            scormService.SetValue("cmi.interactions.3.result", "correct");
            PlayAudio();
            //ChangeVideoClipAndPlay(dobClip);
            PlayVideo("Birthday.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("DOB");
            Phase1.Add("DOB");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
           
        }

        public static void InvokeAddyEvent()
        {
            AddyEvent?.Invoke();

        }

        void OnAskAddy()
        {
            scormService.SetValue("cmi.interactions.4.result", "correct");
            PlayAudio();
            //ChangeVideoClipAndPlay(addyClip);
            PlayVideo("Address.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("Address");
            Phase1.Add("Address");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
           
        }

        public static void InvokeDateEvent()
        {
            DateEvent?.Invoke();

        }

        void OnAskDate()
        {
            scormService.SetValue("cmi.interactions.5.result", "correct");
            PlayAudio();
            //ChangeVideoClipAndPlay(dateClip);
            PlayVideo("Today Date.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("Today");
            Phase1.Add("Today");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
           
        }

        public static void InvokeWhereEvent()
        {
            WhereEvent?.Invoke();

        }

        void OnAskWhere()
        {
            scormService.SetValue("cmi.interactions.6.result", "correct");
            PlayAudio();
            //ChangeVideoClipAndPlay(whereClip);
            PlayVideo("Where are we.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("CurrentLoc");
            Phase1.Add("CurrentLoc");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
           
        }

        public static void InvokeLunchEvent()
        {
            LunchEvent?.Invoke();

        }

        void OnAskLunch()
        {
            scormService.SetValue("cmi.interactions.7.result", "correct");
            PlayAudio();
            //ChangeVideoClipAndPlay(lunchClip);
            PlayVideo("Lunch today.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("Lunch");
            Phase1.Add("Lunch");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
           
        }

        public static void InvokeSwallowEvent()
        {
            SwallowEvent?.Invoke();

        }

        void OnAskSwallow()
        {
            scormService.SetValue("cmi.interactions.8.result", "correct");
            PlayAudio();
            //ChangeVideoClipAndPlay(swallowClip);
            PlayVideo("Difficulty swallowing.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("DiffSwallow");
            Phase1.Add("DiffSwallow");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
            
        }

        public static void InvokeOralMechStartEvent()
        {
            OralMechStartEvent?.Invoke();

        }

        void OnOralMechStart()
        {
            scormService.SetValue("cmi.interactions.9.result", "correct");
            PlayAudio();
            //ChangeVideoClipAndPlay(swallowClip);
            PlayVideo("Fine.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OralMechStart");
            Phase1.Add("OralMechStart");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }

        }

        public static void InvokeNullEvent()
        {
            NullEvent?.Invoke();

        }

        void OnNull()
        {

            PlayAudio();
            PlayVideo("Null.mp4");

        }

        public static void InvokeOMOneEvent()
        {
            OMOneEvent?.Invoke();
        }

        void OnOMOne()
        {
            scormService.SetValue("cmi.interactions.10.result", "correct");
            PlayAudio();
            PlayVideo("OMOne.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMOne");
            Phase2.Add("OMOne");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMTwoEvent()
        {
            OMTwoEvent?.Invoke();
        }

        void OnOMTwo()
        {
            scormService.SetValue("cmi.interactions.11.result", "correct");
            PlayAudio();
            PlayVideo("OMTwo.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMTwo");
            Phase2.Add("OMTwo");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMThreeEvent()
        {
            OMThreeEvent?.Invoke();
        }

        void OnOMThree()
        {
            scormService.SetValue("cmi.interactions.12.result", "correct");
            PlayAudio();
            PlayVideo("OMThree.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMThree");
            Phase2.Add("OMThree");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMFourEvent()
        {
            OMFourEvent?.Invoke();
        }

        void OnOMFour()
        {
            scormService.SetValue("cmi.interactions.13.result", "correct");
            PlayAudio();
            PlayVideo("OMFour.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMFour");
            Phase2.Add("OMFour");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMFiveEvent()
        {
            OMFiveEvent?.Invoke();
        }

        void OnOMFive()
        {
            scormService.SetValue("cmi.interactions.14.result", "correct");
            PlayAudio();
            PlayVideo("OMFive.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMFive");
            Phase2.Add("OMFive");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMSixEvent()
        {
            OMSixEvent?.Invoke();
        }

        void OnOMSix()
        {
            scormService.SetValue("cmi.interactions.15.result", "correct");
            PlayAudio();
            PlayVideo("OMSix.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMSix");
            Phase2.Add("OMSix");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMSevenEvent()
        {
            OMSevenEvent?.Invoke();
        }

        void OnOMSeven()
        {
            scormService.SetValue("cmi.interactions.16.result", "correct");
            PlayAudio();
            PlayVideo("OMSeven.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMSeven");
            Phase2.Add("OMSeven");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMEightEvent()
        {
            OMEightEvent?.Invoke();
        }

        void OnOMEight()
        {
            scormService.SetValue("cmi.interactions.17.result", "correct");
            PlayAudio();
            PlayVideo("OMEight.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMEight");
            Phase2.Add("OMEight");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMNineEvent()
        {
            OMNineEvent?.Invoke();
        }

        void OnOMNine()
        {
            scormService.SetValue("cmi.interactions.18.result", "correct");
            PlayAudio();
            PlayVideo("OMNine.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMNine");
            Phase2.Add("OMNine");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMTenEvent()
        {
            OMTenEvent?.Invoke();
        }

        void OnOMTen()
        {
            scormService.SetValue("cmi.interactions.19.result", "correct");
            PlayAudio();
            PlayVideo("OMTen.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMTen");
            Phase2.Add("OMTen");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMElevenEvent()
        {
            OMElevenEvent?.Invoke();
        }

        void OnOMEleven()
        {
            scormService.SetValue("cmi.interactions.20.result", "correct");
            PlayAudio();
            PlayVideo("OMEleven.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMEleven");
            Phase2.Add("OMEleven");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMTwelveEvent()
        {
            OMTwelveEvent?.Invoke();
        }

        void OnOMTwelve()
        {
            scormService.SetValue("cmi.interactions.21.result", "correct");
            PlayAudio();
            PlayVideo("OMTwelve.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMTwelve");
            Phase2.Add("OMTwelve");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMThirteenEvent()
        {
            OMThirteenEvent?.Invoke();
        }

        void OnOMThirteen()
        {
            scormService.SetValue("cmi.interactions.22.result", "correct");
            PlayAudio();
            PlayVideo("OMThirteen.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMThirteen");
            Phase2.Add("OMThirteen");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMFourteenEvent()
        {
            OMFourteenEvent?.Invoke();
        }

        void OnOMFourteen()
        {
            scormService.SetValue("cmi.interactions.23.result", "correct");
            PlayAudio();
            PlayVideo("OMFourteen.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMFourteen");
            Phase2.Add("OMFourteen");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMFifteenEvent()
        {
            OMFifteenEvent?.Invoke();
        }

        void OnOMFifteen()
        {
            scormService.SetValue("cmi.interactions.24.result", "correct");
            PlayAudio();
            PlayVideo("OMFifteen.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMFifteen");
            Phase2.Add("OMFifteen");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMSixteenEvent()
        {
            OMSixteenEvent?.Invoke();
        }

        void OnOMSixteen()
        {
            scormService.SetValue("cmi.interactions.25.result", "correct");
            PlayAudio();
            PlayVideo("OMSixteen.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMSixteen");
            Phase2.Add("OMSixteen");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMSeventeenEvent()
        {
            OMSeventeenEvent?.Invoke();
        }

        void OnOMSeventeen()
        {
            scormService.SetValue("cmi.interactions.26.result", "correct");
            PlayAudio();
            PlayVideo("OMSeventeen.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMSeventeen");
            Phase2.Add("OMSeventeen");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMEighteenEvent()
        {
            OMEighteenEvent?.Invoke();
        }

        void OnOMEighteen()
        {
            scormService.SetValue("cmi.interactions.27.result", "correct");
            PlayAudio();
            PlayVideo("OMEighteen.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMEighteen");
            Phase2.Add("OMEighteen");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }

        public static void InvokeOMNineteenEvent()
        {
            OMNineteenEvent?.Invoke();
        }

        void OnOMNineteen()
        {
            scormService.SetValue("cmi.interactions.28.result", "correct");
            PlayAudio();
            PlayVideo("OMNineteen.mp4");
            float baseScore = scormService.GetRawScore();
            float score = baseScore + 14.2857142857f;
            scormService.SetRawScore(score);
            scormService.Commit();
            QuestionAsked("OMNineteen");
            Phase2.Add("OMNineteen");
            if (Phase1Status == true)
            {
                GetPhase1QuestionCount();
            }
            else if (Phase2Status == true)
            {
                GetPhase2QuestionCount();
            }
        }


    }
}