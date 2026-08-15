using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using System.Text;
using UnityEngine.XR;

public class MyQuestionManager : MonoBehaviour
{
    public MyQuestions myQuestions; // Reference to the MyQuestions script with chemistry questions
    public TMP_Text questionTitleText; // Reference to the question title TMP
    public List<Button> optionButtons; // List of the four option buttons
    public TMP_Text[] optionTexts; // Array of TMP texts for the options (child of the buttons)
    public Button nextButton; // Reference to the next button
    public GameObject scoreCanvas; // Reference to the score Canvas
    public GameObject mainCanvas; // Reference to the main Canvas
    public TMP_Text scoreText; // Reference to the score text on the Canvas
    public GameObject passCanvas;
    public GameObject failCanvas;
    public GameObject failMusic;

    public GameObject feedbackCanvas; // Reference to the feedback Canvas
    public TMP_Text feedbackText; // Reference to the feedback TMP text
    public Button feedbackNextButton; // Reference to the feedback Next button

    private int[] answerCorrectness = new int[8]; // Stores 1 for correct and 0 for incorrect (for 8 questions)
    private List<int> playerAnswers = new List<int>(); // Stores the index of the selected option for each question

    public List<GameObject> questionVideos; // List of video objects for each chemistry question
    public List<GameObject> feedbackImagesQ1;
    public List<GameObject> feedbackImagesQ2;
    public List<GameObject> feedbackImagesQ3;
    public List<GameObject> feedbackImagesQ4;
    public List<GameObject> feedbackImagesQ5;
    public List<GameObject> feedbackImagesQ6;
    public List<GameObject> feedbackImagesQ7;
    public List<GameObject> feedbackImagesQ8;

    public AudioSource rightAnswerAudio; // AudioSource for correct answer sound
    public AudioSource wrongAnswerAudio; // AudioSource for incorrect answer sound
    public List<AudioClip> rightAnswerClips; // List of AudioClips for correct answers
    public List<AudioClip> wrongAnswerClips; // List of AudioClips for incorrect answers

    private List<MyQuestions.Question> questions; // List to hold all chemistry questions
    private int currentQuestionIndex = 0; // Track the current question index
    public int score; // Track the player's score

    private float vibrationDuration = 1.0f; // Duration for controller vibration in VR
    private float vibrationAmplitude = 1.0f; // Amplitude range from 0 to 1

    void Start()
    {
        Debug.Log("MyQuestionManager Start called");
        if (scoreText == null) Debug.LogError("scoreText is not assigned in Inspector!");
        if (scoreCanvas == null) Debug.LogError("scoreCanvas is not assigned in Inspector!");

        mainCanvas.SetActive(true);
        scoreCanvas.SetActive(false);
        feedbackCanvas.SetActive(false);
        passCanvas.SetActive(false);
        failCanvas.SetActive(false);
        failMusic.SetActive(false);

        SetupAndSignIn();
        questions = myQuestions.GetQuestions(); // Get 8 chemistry questions
        SetQuestion(currentQuestionIndex);

        for (int i = 0; i < optionButtons.Count; i++)
        {
            int optionIndex = i;
            optionButtons[i].onClick.AddListener(() => OnOptionSelected(optionIndex));
        }

        feedbackNextButton.onClick.AddListener(NextQuestionAfterFeedback);

        foreach (var video in questionVideos)
        {
            video.SetActive(false);
        }
        ShowVideoForCurrentQuestion();
    }

    void SetQuestion(int index)
    {
        Debug.Log($"Setting question {index}");
        if (index < questions.Count)
        {
            MyQuestions.Question question = questions[index];
            questionTitleText.text = question.questionText;

            for (int i = 0; i < optionButtons.Count; i++)
            {
                if (i < question.options.Count)
                {
                    optionTexts[i].text = question.options[i];
                    ResetOptionFormatting(i);
                }
            }
        }
        else
        {
            Debug.LogWarning("No more questions available.");
        }
    }

    void ShowVideoForCurrentQuestion()
    {
        Debug.Log($"Showing video for question {currentQuestionIndex}");
        for (int i = 0; i < questionVideos.Count; i++)
        {
            questionVideos[i].SetActive(i == currentQuestionIndex);
        }
    }

    void HideAllVideos()
    {
        foreach (var video in questionVideos)
        {
            video.SetActive(false);
        }
    }

    void OnOptionSelected(int optionIndex)
    {
        Debug.Log($"Option {optionIndex} selected for question {currentQuestionIndex}");
        if (optionIndex >= 0 && optionIndex < optionButtons.Count)
        {
            MyQuestions.Question currentQuestion = questions[currentQuestionIndex];

            // Store the selected answer
            playerAnswers.Add(optionIndex);

            if (optionIndex == currentQuestion.correctAnswerIndex)
            {
                optionButtons[optionIndex].GetComponent<Image>().color = Color.green;
                AudioClip randomRightClip = rightAnswerClips[Random.Range(0, rightAnswerClips.Count)];
                rightAnswerAudio.clip = randomRightClip;
                rightAnswerAudio.Play();
                score++;
                answerCorrectness[currentQuestionIndex] = 1;
            }
            else
            {
                optionButtons[optionIndex].GetComponent<Image>().color = Color.red;
                optionButtons[currentQuestion.correctAnswerIndex].GetComponent<Image>().color = Color.green;
                AudioClip randomWrongClip = wrongAnswerClips[Random.Range(0, wrongAnswerClips.Count)];
                wrongAnswerAudio.clip = randomWrongClip;
                wrongAnswerAudio.Play();
                StartCoroutine(VibrateController(XRNode.RightHand));
                answerCorrectness[currentQuestionIndex] = 0;
            }

            HideAllVideos();
            StartCoroutine(HandleFeedbackWithDelay(currentQuestion.feedback[optionIndex]));
        }
    }

    IEnumerator VibrateController(XRNode node)
    {
        var device = InputDevices.GetDeviceAtXRNode(node);
        if (device.isValid)
        {
            device.SendHapticImpulse(0, vibrationAmplitude, vibrationDuration);
            yield return new WaitForSeconds(vibrationDuration);
            device.StopHaptics();
        }
    }

    IEnumerator HandleFeedbackWithDelay(string feedback)
    {
        foreach (Button button in optionButtons)
        {
            button.interactable = false;
        }

        yield return new WaitForSeconds(2);

        ShowFeedback(feedback);
    }

    void ShowFeedback(string feedback)
    {
        Debug.Log($"Showing feedback: {feedback}");
        feedbackCanvas.SetActive(true);
        mainCanvas.SetActive(false);
        feedbackText.text = feedback;

        List<GameObject> currentFeedbackImages = GetFeedbackImagesForCurrentQuestion();
        if (currentFeedbackImages != null && currentFeedbackImages.Count > 0)
        {
            int randomIndex = Random.Range(0, currentFeedbackImages.Count);
            currentFeedbackImages[randomIndex].SetActive(true);
        }
    }

    void NextQuestionAfterFeedback()
    {
        Debug.Log($"Moving to next question or score screen. Current index: {currentQuestionIndex}");
        feedbackCanvas.SetActive(false);
        mainCanvas.SetActive(true);

        List<GameObject> currentFeedbackImages = GetFeedbackImagesForCurrentQuestion();
        if (currentFeedbackImages != null)
        {
            foreach (var image in currentFeedbackImages)
            {
                image.SetActive(false);
            }
        }

        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Count)
        {
            SetQuestion(currentQuestionIndex);
            ShowVideoForCurrentQuestion();
            foreach (Button button in optionButtons)
            {
                button.interactable = true;
            }
        }
        else
        {
            feedbackCanvas.SetActive(false);
            StartCoroutine(ShowScoreAfterDelay());
        }
    }

    void ResetOptionFormatting(int optionIndex)
    {
        optionButtons[optionIndex].GetComponent<Image>().color = Color.yellow;
    }

    IEnumerator TypewriterEffect(TMP_Text targetText, string fullText, float delay = 0.05f)
    {
        if (targetText == null)
        {
            Debug.LogError("TypewriterEffect: targetText is null!");
            yield break;
        }

        Debug.Log($"Starting typewriter effect for text: {fullText}");
        
        StringBuilder sb = new StringBuilder();

        foreach (char c in fullText)
        {
            sb.Append(c);
            targetText.text = sb.ToString();
            yield return new WaitForSeconds(delay);
        }
        Debug.Log("Typewriter effect completed");
    }

    IEnumerator ShowScoreAfterDelay(float delay = 1f)
    {
        Debug.Log($"Waiting {delay} seconds before showing score");
        yield return new WaitForSeconds(delay);
        DisplayScore();
    }

    void DisplayScore()
    {
        Debug.Log($"Displaying score. Score: {score}, Questions: {questions.Count}, Answers: {string.Join(", ", playerAnswers)}");
        mainCanvas.SetActive(false);
        feedbackCanvas.SetActive(false);
        scoreCanvas.SetActive(true);

        if (scoreText == null)
        {
            Debug.LogError("scoreText is null in DisplayScore!");
            return;
        }

        string feedbackMessage = score switch
        {
            8 => "Outstanding performance in the VR chemistry lab! Your mastery of lab safety and chemical principles is exemplary. " +
                 "You're ready to handle experiments with precision and care. Excellent work!",
            >= 5 => "Good effort in the VR chemistry lab, but minor errors could lead to safety risks or experimental inaccuracies. " +
                    "Review the feedback to understand where you went wrong and ensure safer lab practices in the future.",
            >= 4 => "Your performance in the VR chemistry lab shows some understanding, but significant gaps remain. " +
                    "Mistakes in lab procedures or chemical knowledge could lead to serious issues. Review the material carefully to improve.",
            _ => "This performance in the VR chemistry lab is concerning. Incorrect handling of chemicals or equipment can be dangerous. " +
                 "Please thoroughly review the lab protocols and feedback to ensure safe and accurate practices."
        };
        bool isPass = score >= 5;
        passCanvas.SetActive(isPass);
        failCanvas.SetActive(!isPass);
        failMusic.SetActive(!isPass);

        // Fallback: Set text directly
        // scoreText.text = feedbackMessage;
        StartCoroutine(ShowScoreWithTypewriterEffect(feedbackMessage));
    }

    IEnumerator ShowScoreWithTypewriterEffect(string feedbackMessage)
    {
        Debug.Log("Starting ShowScoreWithTypewriterEffect");
        scoreText.text = "";
        // Display feedback message
        // yield return StartCoroutine(TypewriterEffect(scoreText, feedbackMessage));

        // Display score
        string scoreMessage = $"\nYour Score: {score} / {questions.Count}.";
        yield return StartCoroutine(TypewriterEffect(scoreText, feedbackMessage + scoreText.text + scoreMessage));

        // // Display answers
        // StringBuilder answersText = new StringBuilder("\nYour Answers:\n");
        // for (int i = 0; i < playerAnswers.Count; i++)
        // {
        //     char optionLetter = (char)('A' + playerAnswers[i]);
        //     answersText.AppendLine($"Question {i + 1}: {optionLetter}");
        // }
        // yield return StartCoroutine(TypewriterEffect(scoreText, scoreText.text + answersText.ToString()));

        yield return SaveData();
        Debug.Log("ShowScoreWithTypewriterEffect completed");
    }

    async void SetupAndSignIn()
    {
        try
        {
            await UnityServices.InitializeAsync();
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log("Unity Services initialized and signed in");
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error initializing Unity Services: " + ex.Message);
            if (scoreText != null) scoreText.text = "Error connecting to services. Please try again.";
        }
    }

    async System.Threading.Tasks.Task SaveData()
    {
        try
        {
            Dictionary<string, string> savedData = await CloudSaveService.Instance.Data.LoadAllAsync();
            // int currentLevel = 11111;

            // foreach (var entry in savedData)
            // {
            //     if (int.TryParse(entry.Key, out int level))
            //     {
            //         currentLevel = Mathf.Max(currentLevel, level);
            //     }
            // }

            // int newLevel = currentLevel + 1;
            // var data = new Dictionary<string, object>
            // {
            //     { newLevel.ToString(), new Dictionary<string, object>
            //         {
            //             { "score", score },
            //             { "answers", answerCorrectness },
            //             { "playerAnswers", playerAnswers.ToArray() }
            //         }
            //     }
            // };
            string uniqueId = System.DateTime.UtcNow.Ticks.ToString(); // or use Guid.NewGuid().ToString()

            var data = new Dictionary<string, object>
            {
                { uniqueId, new Dictionary<string, object>
                    {
                        { "score", score },
                        { "answers", answerCorrectness },
                        { "playerAnswers", playerAnswers.ToArray() }           // optional metadata
                    }
                }
};


            await CloudSaveService.Instance.Data.ForceSaveAsync(data);
            // Debug.Log($"Data saved successfully with level {newLevel}");
            Debug.Log($"Data saved successfully with level {uniqueId}");

        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error saving data: " + ex.Message);
            if (scoreText != null) scoreText.text = "Error saving data. Please try again.";
        }
    }

    List<GameObject> GetFeedbackImagesForCurrentQuestion()
    {
        return currentQuestionIndex switch
        {
            0 => feedbackImagesQ1,
            1 => feedbackImagesQ2,
            2 => feedbackImagesQ3,
            3 => feedbackImagesQ4,
            4 => feedbackImagesQ5,
            5 => feedbackImagesQ6,
            6 => feedbackImagesQ7,
            7 => feedbackImagesQ8,
            _ => null
        };
    }
}




// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;
// using System.Collections;
// using Unity.Services.Core;
// using Unity.Services.Authentication;
// using Unity.Services.CloudSave;
// using System.Text;
// using UnityEngine.XR;
// using System.Threading.Tasks;

// public class MyQuestionManager : MonoBehaviour
// {
//     public MyQuestions myQuestions; // Reference to the MyQuestions script with chemistry questions
//     public TMP_Text questionTitleText; // Reference to the question title TMP
//     public List<Button> optionButtons; // List of the four option buttons
//     public TMP_Text[] optionTexts; // Array of TMP texts for the options (child of the buttons)
//     public Button nextButton; // Reference to the next button
//     public GameObject scoreCanvas; // Reference to the score Canvas
//     public GameObject mainCanvas; // Reference to the main Canvas
//     public TMP_Text scoreText; // Reference to the score text on the Canvas
//     public GameObject passCanvas;
//     public GameObject failCanvas;
//     public GameObject failMusic;

//     public GameObject feedbackCanvas; // Reference to the feedback Canvas
//     public TMP_Text feedbackText; // Reference to the feedback TMP text
//     public Button feedbackNextButton; // Reference to the feedback Next button

//     private int[] answerCorrectness = new int[8]; // Stores 1 for correct and 0 for incorrect (for 8 questions)
//     private List<int> playerAnswers = new List<int>(); // Stores the index of the selected option for each question

//     public List<GameObject> questionVideos; // List of video objects for each chemistry question
//     public List<GameObject> feedbackImagesQ1;
//     public List<GameObject> feedbackImagesQ2;
//     public List<GameObject> feedbackImagesQ3;
//     public List<GameObject> feedbackImagesQ4;
//     public List<GameObject> feedbackImagesQ5;
//     public List<GameObject> feedbackImagesQ6;
//     public List<GameObject> feedbackImagesQ7;
//     public List<GameObject> feedbackImagesQ8;

//     public AudioSource rightAnswerAudio; // AudioSource for correct answer sound
//     public AudioSource wrongAnswerAudio; // AudioSource for incorrect answer sound
//     public List<AudioClip> rightAnswerClips; // List of AudioClips for correct answers
//     public List<AudioClip> wrongAnswerClips; // List of AudioClips for incorrect answers

//     private List<MyQuestions.Question> questions; // List to hold all chemistry questions
//     private int currentQuestionIndex = 0; // Track the current question index
//     public int score; // Track the player's score

//     private float vibrationDuration = 1.0f; // Duration for controller vibration in VR
//     private float vibrationAmplitude = 1.0f; // Amplitude range from 0 to 1

//     void Start()
//     {
//         Debug.Log("MyQuestionManager Start called");
//         if (scoreText == null) Debug.LogError("scoreText is not assigned in Inspector!");
//         if (scoreCanvas == null) Debug.LogError("scoreCanvas is not assigned in Inspector!");

//         mainCanvas.SetActive(true);
//         scoreCanvas.SetActive(false);
//         feedbackCanvas.SetActive(false);
//         passCanvas.SetActive(false);
//         failCanvas.SetActive(false);
//         failMusic.SetActive(false);

//         // Start InitializeQuiz coroutine
//         StartCoroutine(InitializeQuiz());
//     }

//     IEnumerator InitializeQuiz()
//     {
//         Debug.Log("Starting InitializeQuiz");
//         // Activate scoreCanvas for sign-in message
//         scoreCanvas.SetActive(true);
//         mainCanvas.SetActive(false);

//         // Call SetupAndSignIn and wait for completion
//         Task<bool> signInTask = SetupAndSignIn();
//         yield return new WaitUntil(() => signInTask.IsCompleted);

//         bool signInSuccess = false;
//         try
//         {
//             signInSuccess = signInTask.Result;
//         }
//         catch (System.Exception ex)
//         {
//             Debug.LogError("Error in InitializeQuiz during SetupAndSignIn: " + ex.Message);
//         }

//         // Display sign-in result
//         yield return StartCoroutine(DisplaySignInResult(signInSuccess));

//         // Wait briefly to let the user see the message
//         yield return new WaitForSeconds(2f);

//         // Deactivate scoreCanvas and activate mainCanvas
//         scoreCanvas.SetActive(false);
//         mainCanvas.SetActive(true);

//         // Setup quiz
//         questions = myQuestions.GetQuestions(); // Get 8 chemistry questions
//         SetQuestion(currentQuestionIndex);

//         for (int i = 0; i < optionButtons.Count; i++)
//         {
//             int optionIndex = i;
//             optionButtons[i].onClick.AddListener(() => OnOptionSelected(optionIndex));
//         }

//         feedbackNextButton.onClick.AddListener(NextQuestionAfterFeedback);

//         foreach (var video in questionVideos)
//         {
//             video.SetActive(false);
//         }
//         ShowVideoForCurrentQuestion();
//         Debug.Log("InitializeQuiz completed");
//     }

//     async Task<bool> SetupAndSignIn()
//     {
//         Debug.Log("Starting SetupAndSignIn");
//         if (scoreText == null)
//         {
//             Debug.LogError("scoreText is null in SetupAndSignIn!");
//             return false;
//         }

//         try
//         {
//             await UnityServices.InitializeAsync();
//             await AuthenticationService.Instance.SignInAnonymouslyAsync();
//             Debug.Log("Unity Services initialized and signed in successfully");
//             return true;
//         }
//         catch (System.Exception ex)
//         {
//             Debug.LogError("Error initializing Unity Services: " + ex.Message);
//             return false;
//         }
//     }

//     IEnumerator DisplaySignInResult(bool success)
//     {
//         if (scoreText == null)
//         {
//             Debug.LogError("scoreText is null in DisplaySignInResult!");
//             yield break;
//         }

//         string signInMessage = success
//             ? "Unity Services initialized and signed in successfully"
//             : "Error connecting to services. Please try again.";
//         yield return StartCoroutine(TypewriterEffect(scoreText, signInMessage));
//     }

//     void SetQuestion(int index)
//     {
//         Debug.Log($"Setting question {index}");
//         if (index < questions.Count)
//         {
//             MyQuestions.Question question = questions[index];
//             questionTitleText.text = question.questionText;

//             for (int i = 0; i < optionButtons.Count; i++)
//             {
//                 if (i < question.options.Count)
//                 {
//                     optionTexts[i].text = question.options[i];
//                     ResetOptionFormatting(i);
//                 }
//             }
//         }
//         else
//         {
//             Debug.LogWarning("No more questions available.");
//         }
//     }

//     void ShowVideoForCurrentQuestion()
//     {
//         Debug.Log($"Showing video for question {currentQuestionIndex}");
//         for (int i = 0; i < questionVideos.Count; i++)
//         {
//             questionVideos[i].SetActive(i == currentQuestionIndex);
//         }
//     }

//     void HideAllVideos()
//     {
//         foreach (var video in questionVideos)
//         {
//             video.SetActive(false);
//         }
//     }

//     void OnOptionSelected(int optionIndex)
//     {
//         Debug.Log($"Option {optionIndex} selected for question {currentQuestionIndex}");
//         if (optionIndex >= 0 && optionIndex < optionButtons.Count)
//         {
//             MyQuestions.Question currentQuestion = questions[currentQuestionIndex];

//             // Store the selected answer
//             playerAnswers.Add(optionIndex);

//             if (optionIndex == currentQuestion.correctAnswerIndex)
//             {
//                 optionButtons[optionIndex].GetComponent<Image>().color = Color.green;
//                 AudioClip randomRightClip = rightAnswerClips[Random.Range(0, rightAnswerClips.Count)];
//                 rightAnswerAudio.clip = randomRightClip;
//                 rightAnswerAudio.Play();
//                 score++;
//                 answerCorrectness[currentQuestionIndex] = 1;
//             }
//             else
//             {
//                 optionButtons[optionIndex].GetComponent<Image>().color = Color.red;
//                 optionButtons[currentQuestion.correctAnswerIndex].GetComponent<Image>().color = Color.green;
//                 AudioClip randomWrongClip = wrongAnswerClips[Random.Range(0, wrongAnswerClips.Count)];
//                 wrongAnswerAudio.clip = randomWrongClip;
//                 wrongAnswerAudio.Play();
//                 StartCoroutine(VibrateController(XRNode.RightHand));
//                 answerCorrectness[currentQuestionIndex] = 0;
//             }

//             HideAllVideos();
//             StartCoroutine(HandleFeedbackWithDelay(currentQuestion.feedback[optionIndex]));
//         }
//     }

//     IEnumerator VibrateController(XRNode node)
//     {
//         var device = InputDevices.GetDeviceAtXRNode(node);
//         if (device.isValid)
//         {
//             device.SendHapticImpulse(0, vibrationAmplitude, vibrationDuration);
//             yield return new WaitForSeconds(vibrationDuration);
//             device.StopHaptics();
//         }
//     }

//     IEnumerator HandleFeedbackWithDelay(string feedback)
//     {
//         foreach (Button button in optionButtons)
//         {
//             button.interactable = false;
//         }

//         yield return new WaitForSeconds(2);

//         ShowFeedback(feedback);
//     }

//     void ShowFeedback(string feedback)
//     {
//         Debug.Log($"Showing feedback: {feedback}");
//         feedbackCanvas.SetActive(true);
//         mainCanvas.SetActive(false);
//         feedbackText.text = feedback;

//         List<GameObject> currentFeedbackImages = GetFeedbackImagesForCurrentQuestion();
//         if (currentFeedbackImages != null && currentFeedbackImages.Count > 0)
//         {
//             int randomIndex = Random.Range(0, currentFeedbackImages.Count);
//             currentFeedbackImages[randomIndex].SetActive(true);
//         }
//     }

//     void NextQuestionAfterFeedback()
//     {
//         Debug.Log($"Moving to next question or score screen. Current index: {currentQuestionIndex}");
//         feedbackCanvas.SetActive(false);
//         mainCanvas.SetActive(true);

//         List<GameObject> currentFeedbackImages = GetFeedbackImagesForCurrentQuestion();
//         if (currentFeedbackImages != null)
//         {
//             foreach (var image in currentFeedbackImages)
//             {
//                 image.SetActive(false);
//             }
//         }

//         currentQuestionIndex++;

//         if (currentQuestionIndex < questions.Count)
//         {
//             SetQuestion(currentQuestionIndex);
//             ShowVideoForCurrentQuestion();
//             foreach (Button button in optionButtons)
//             {
//                 button.interactable = true;
//             }
//         }
//         else
//         {
//             feedbackCanvas.SetActive(false);
//             StartCoroutine(ShowScoreAfterDelay());
//         }
//     }

//     void ResetOptionFormatting(int optionIndex)
//     {
//         optionButtons[optionIndex].GetComponent<Image>().color = Color.yellow;
//     }

//     IEnumerator TypewriterEffect(TMP_Text targetText, string fullText, float delay = 0.05f)
//     {
//         if (targetText == null)
//         {
//             Debug.LogError("TypewriterEffect: targetText is null!");
//             yield break;
//         }

//         Debug.Log($"Starting typewriter effect for text: {fullText}");
//         targetText.text = "";
//         StringBuilder sb = new StringBuilder();

//         foreach (char c in fullText)
//         {
//             sb.Append(c);
//             targetText.text = sb.ToString();
//             yield return new WaitForSeconds(delay);
//         }
//         Debug.Log("Typewriter effect completed");
//     }

//     IEnumerator ShowScoreAfterDelay(float delay = 1f)
//     {
//         Debug.Log($"Waiting {delay} seconds before showing score");
//         yield return new WaitForSeconds(delay);
//         DisplayScore();
//     }

//     void DisplayScore()
//     {
//         Debug.Log($"Displaying score. Score: {score}, Questions: {questions.Count}, Answers: {string.Join(", ", playerAnswers)}");
//         mainCanvas.SetActive(false);
//         feedbackCanvas.SetActive(false);
//         scoreCanvas.SetActive(true);

//         if (scoreText == null)
//         {
//             Debug.LogError("scoreText is null in DisplayScore!");
//             return;
//         }

//         string feedbackMessage = score switch
//         {
//             8 => "Outstanding performance in the VR chemistry lab! Your mastery of lab safety and chemical principles is exemplary. " +
//                  "You're ready to handle experiments with precision and care. Excellent work!",
//             >= 6 => "Good effort in the VR chemistry lab, but minor errors could lead to safety risks or experimental inaccuracies. " +
//                     "Review the feedback to understand where you went wrong and ensure safer lab practices in the future.",
//             >= 4 => "Your performance in the VR chemistry lab shows some understanding, but significant gaps remain. " +
//                     "Mistakes in lab procedures or chemical knowledge could lead to serious issues. Review the material carefully to improve.",
//             _ => "This performance in the VR chemistry lab is concerning. Incorrect handling of chemicals or equipment can be dangerous. " +
//                  "Please thoroughly review the lab protocols and feedback to ensure safe and accurate practices."
//         };

//         passCanvas.SetActive(score == 8);
//         failCanvas.SetActive(score < 8);
//         failMusic.SetActive(score < 8);

//         // Fallback: Set text directly
//         scoreText.text = feedbackMessage;
//         StartCoroutine(ShowScoreWithTypewriterEffect(feedbackMessage));
//     }

//     IEnumerator ShowScoreWithTypewriterEffect(string feedbackMessage)
//     {
//         Debug.Log("Starting ShowScoreWithTypewriterEffect");
//         // Display feedback message
//         yield return StartCoroutine(TypewriterEffect(scoreText, feedbackMessage));

//         // Display score
//         string scoreMessage = $"\nYour Score: {score} / {questions.Count}. \nYour score has been saved.";
//         yield return StartCoroutine(TypewriterEffect(scoreText, scoreText.text + scoreMessage));

//         // Display answers as a list of indices
//         string answersText = $"\nAnswers: {{{string.Join(", ", playerAnswers)}}}";
//         yield return StartCoroutine(TypewriterEffect(scoreText, scoreText.text + answersText));

//         // Save data and display result
//         Task<(bool, int)> saveTask = SaveData();
//         yield return new WaitUntil(() => saveTask.IsCompleted);

//         bool saveSuccess = false;
//         int newLevel = 0;
//         try
//         {
//             (saveSuccess, newLevel) = saveTask.Result;
//         }
//         catch (System.Exception ex)
//         {
//             Debug.LogError("Error in ShowScoreWithTypewriterEffect during SaveData: " + ex.Message);
//         }
//         yield return StartCoroutine(DisplaySaveResult(saveSuccess, newLevel));

//         Debug.Log("ShowScoreWithTypewriterEffect completed");
//     }

//     async Task<(bool, int)> SaveData()
//     {
//         if (scoreText == null)
//         {
//             Debug.LogError("scoreText is null in SaveData!");
//             return (false, 0);
//         }

//         try
//         {
//             var savedData = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string>());
//             int currentLevel = 220211;

//             foreach (var entry in savedData)
//             {
//                 if (int.TryParse(entry.Key, out int level))
//                 {
//                     currentLevel = Mathf.Max(currentLevel, level);
//                 }
//             }

//             int newLevel = currentLevel + 1;
//             var data = new Dictionary<string, object>
//             {
//                 { newLevel.ToString(), new Dictionary<string, object>
//                     {
//                         { "score", score },
//                         { "answers", answerCorrectness },
//                         { "playerAnswers", playerAnswers.ToArray() }
//                     }
//                 }
//             };

//             await CloudSaveService.Instance.Data.Player.SaveAsync(data);
//             Debug.Log($"Data saved successfully with level {newLevel}");
//             return (true, newLevel);
//         }
//         catch (System.Exception ex)
//         {
//             Debug.LogError("Error saving data: " + ex.Message);
//             return (false, 0);
//         }
//     }

//     IEnumerator DisplaySaveResult(bool success, int newLevel)
//     {
//         if (scoreText == null)
//         {
//             Debug.LogError("scoreText is null in DisplaySaveResult!");
//             yield break;
//         }

//         string saveMessage = success
//             ? $"\nData saved successfully with level {newLevel}"
//             : "\nError saving data. Please try again.";
//         yield return StartCoroutine(TypewriterEffect(scoreText, scoreText.text + saveMessage));
//     }

//     List<GameObject> GetFeedbackImagesForCurrentQuestion()
//     {
//         return currentQuestionIndex switch
//         {
//             0 => feedbackImagesQ1,
//             1 => feedbackImagesQ2,
//             2 => feedbackImagesQ3,
//             3 => feedbackImagesQ4,
//             4 => feedbackImagesQ5,
//             5 => feedbackImagesQ6,
//             6 => feedbackImagesQ7,
//             7 => feedbackImagesQ8,
//             _ => null
//         };
//     }
// }




// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;
// using System.Collections;
// using Unity.Services.Core;
// using Unity.Services.Authentication;
// using Unity.Services.CloudSave;
// using System.Text;
// using UnityEngine.XR;
// using System.Threading.Tasks;

// public class MyQuestionManager : MonoBehaviour
// {
//     public MyQuestions myQuestions; // Reference to the MyQuestions script with chemistry questions
//     public TMP_Text questionTitleText; // Reference to the question title TMP
//     public List<Button> optionButtons; // List of the four option buttons
//     public TMP_Text[] optionTexts; // Array of TMP texts for the options (child of the buttons)
//     public Button nextButton; // Reference to the next button
//     public GameObject scoreCanvas; // Reference to the score Canvas
//     public GameObject mainCanvas; // Reference to the main Canvas
//     public TMP_Text scoreText; // Reference to the score text on the Canvas
//     public GameObject passCanvas;
//     public GameObject failCanvas;
//     public GameObject failMusic;

//     public GameObject feedbackCanvas; // Reference to the feedback Canvas
//     public TMP_Text feedbackText; // Reference to the feedback TMP text
//     public Button feedbackNextButton; // Reference to the feedback Next button

//     private int[] answerCorrectness = new int[8]; // Stores 1 for correct and 0 for incorrect (for 8 questions)
//     private List<int> playerAnswers = new List<int>(); // Stores the index of the selected option for each question

//     public List<GameObject> questionVideos; // List of video objects for each chemistry question
//     public List<GameObject> feedbackImagesQ1;
//     public List<GameObject> feedbackImagesQ2;
//     public List<GameObject> feedbackImagesQ3;
//     public List<GameObject> feedbackImagesQ4;
//     public List<GameObject> feedbackImagesQ5;
//     public List<GameObject> feedbackImagesQ6;
//     public List<GameObject> feedbackImagesQ7;
//     public List<GameObject> feedbackImagesQ8;

//     public AudioSource rightAnswerAudio; // AudioSource for correct answer sound
//     public AudioSource wrongAnswerAudio; // AudioSource for incorrect answer sound
//     public List<AudioClip> rightAnswerClips; // List of AudioClips for correct answers
//     public List<AudioClip> wrongAnswerClips; // List of AudioClips for incorrect answers

//     private List<MyQuestions.Question> questions; // List to hold all chemistry questions
//     private int currentQuestionIndex = 0; // Track the current question index
//     public int score; // Track the player's score

//     private float vibrationDuration = 1.0f; // Duration for controller vibration in VR
//     private float vibrationAmplitude = 1.0f; // Amplitude range from 0 to 1

//     void Start()
//     {
//         if (scoreText == null)
//         {
//             // Log removed to avoid debugging output
//             return;
//         }
//         if (scoreCanvas == null)
//         {
//             // Log removed to avoid debugging output
//             return;
//         }

//         mainCanvas.SetActive(true);
//         scoreCanvas.SetActive(false);
//         feedbackCanvas.SetActive(false);
//         passCanvas.SetActive(false);
//         failCanvas.SetActive(false);
//         failMusic.SetActive(false);

//         StartCoroutine(InitializeQuiz());
//     }

//     IEnumerator InitializeQuiz()
//     {
//         scoreCanvas.SetActive(true);
//         mainCanvas.SetActive(false);

//         Task<bool> signInTask = SetupAndSignIn();
//         yield return new WaitUntil(() => signInTask.IsCompleted);

//         bool signInSuccess = false;
//         try
//         {
//             signInSuccess = signInTask.Result;
//         }
//         catch (System.Exception)
//         {
//             // Log removed to avoid debugging output
//         }

//         yield return StartCoroutine(DisplaySignInResult(signInSuccess));

//         yield return new WaitForSeconds(2f);

//         scoreCanvas.SetActive(false);
//         mainCanvas.SetActive(true);

//         questions = myQuestions.GetQuestions();
//         SetQuestion(currentQuestionIndex);

//         for (int i = 0; i < optionButtons.Count; i++)
//         {
//             int optionIndex = i;
//             optionButtons[i].onClick.AddListener(() => OnOptionSelected(optionIndex));
//         }

//         feedbackNextButton.onClick.AddListener(NextQuestionAfterFeedback);

//         foreach (var video in questionVideos)
//         {
//             video.SetActive(false);
//         }
//         ShowVideoForCurrentQuestion();
//     }

//     async Task<bool> SetupAndSignIn()
//     {
//         if (scoreText == null)
//         {
//             // Log removed to avoid debugging output
//             return false;
//         }

//         try
//         {
//             await UnityServices.InitializeAsync();
//             await AuthenticationService.Instance.SignInAnonymouslyAsync();
//             return true;
//         }
//         catch (System.Exception)
//         {
//             // Log removed to avoid debugging output
//             return false;
//         }
//     }

//     IEnumerator DisplaySignInResult(bool success)
//     {
//         if (scoreText == null)
//         {
//             // Log removed to avoid debugging output
//             yield break;
//         }

//         string signInMessage = success
//             ? "Unity Services initialized and signed in successfully"
//             : "Error connecting to services. Please try again.";
//         yield return StartCoroutine(TypewriterEffect(scoreText, signInMessage));
//     }

//     void SetQuestion(int index)
//     {
//         if (index < questions.Count)
//         {
//             MyQuestions.Question question = questions[index];
//             questionTitleText.text = question.questionText;

//             for (int i = 0; i < optionButtons.Count; i++)
//             {
//                 if (i < question.options.Count)
//                 {
//                     optionTexts[i].text = question.options[i];
//                     ResetOptionFormatting(i);
//                 }
//             }
//         }
//     }

//     void ShowVideoForCurrentQuestion()
//     {
//         for (int i = 0; i < questionVideos.Count; i++)
//         {
//             questionVideos[i].SetActive(i == currentQuestionIndex);
//         }
//     }

//     void HideAllVideos()
//     {
//         foreach (var video in questionVideos)
//         {
//             video.SetActive(false);
//         }
//     }

//     void OnOptionSelected(int optionIndex)
//     {
//         if (optionIndex >= 0 && optionIndex < optionButtons.Count)
//         {
//             MyQuestions.Question currentQuestion = questions[currentQuestionIndex];

//             playerAnswers.Add(optionIndex);

//             if (optionIndex == currentQuestion.correctAnswerIndex)
//             {
//                 optionButtons[optionIndex].GetComponent<Image>().color = Color.green;
//                 AudioClip randomRightClip = rightAnswerClips[Random.Range(0, rightAnswerClips.Count)];
//                 rightAnswerAudio.clip = randomRightClip;
//                 rightAnswerAudio.Play();
//                 score++;
//                 answerCorrectness[currentQuestionIndex] = 1;
//             }
//             else
//             {
//                 optionButtons[optionIndex].GetComponent<Image>().color = Color.red;
//                 optionButtons[currentQuestion.correctAnswerIndex].GetComponent<Image>().color = Color.green;
//                 AudioClip randomWrongClip = wrongAnswerClips[Random.Range(0, wrongAnswerClips.Count)];
//                 wrongAnswerAudio.clip = randomWrongClip;
//                 wrongAnswerAudio.Play();
//                 StartCoroutine(VibrateController(XRNode.RightHand));
//                 answerCorrectness[currentQuestionIndex] = 0;
//             }

//             HideAllVideos();
//             StartCoroutine(HandleFeedbackWithDelay(currentQuestion.feedback[optionIndex]));
//         }
//     }

//     IEnumerator VibrateController(XRNode node)
//     {
//         var device = InputDevices.GetDeviceAtXRNode(node);
//         if (device.isValid)
//         {
//             device.SendHapticImpulse(0, vibrationAmplitude, vibrationDuration);
//             yield return new WaitForSeconds(vibrationDuration);
//             device.StopHaptics();
//         }
//     }

//     IEnumerator HandleFeedbackWithDelay(string feedback)
//     {
//         foreach (Button button in optionButtons)
//         {
//             button.interactable = false;
//         }

//         yield return new WaitForSeconds(2);

//         ShowFeedback(feedback);
//     }

//     void ShowFeedback(string feedback)
//     {
//         feedbackCanvas.SetActive(true);
//         mainCanvas.SetActive(false);
//         feedbackText.text = feedback;

//         List<GameObject> currentFeedbackImages = GetFeedbackImagesForCurrentQuestion();
//         if (currentFeedbackImages != null && currentFeedbackImages.Count > 0)
//         {
//             int randomIndex = Random.Range(0, currentFeedbackImages.Count);
//             currentFeedbackImages[randomIndex].SetActive(true);
//         }
//     }

//     void NextQuestionAfterFeedback()
//     {
//         feedbackCanvas.SetActive(false);
//         mainCanvas.SetActive(true);

//         List<GameObject> currentFeedbackImages = GetFeedbackImagesForCurrentQuestion();
//         if (currentFeedbackImages != null)
//         {
//             foreach (var image in currentFeedbackImages)
//             {
//                 image.SetActive(false);
//             }
//         }

//         currentQuestionIndex++;

//         if (currentQuestionIndex < questions.Count)
//         {
//             SetQuestion(currentQuestionIndex);
//             ShowVideoForCurrentQuestion();
//             foreach (Button button in optionButtons)
//             {
//                 button.interactable = true;
//             }
//         }
//         else
//         {
//             feedbackCanvas.SetActive(false);
//             StartCoroutine(ShowScoreAfterDelay());
//         }
//     }

//     void ResetOptionFormatting(int optionIndex)
//     {
//         optionButtons[optionIndex].GetComponent<Image>().color = Color.yellow;
//     }

//     IEnumerator TypewriterEffect(TMP_Text targetText, string fullText, float delay = 0.05f)
//     {
//         if (targetText == null)
//         {
//             // Log removed to avoid debugging output
//             yield break;
//         }

//         targetText.text = "";
//         StringBuilder sb = new StringBuilder();

//         foreach (char c in fullText)
//         {
//             sb.Append(c);
//             targetText.text = sb.ToString();
//             yield return new WaitForSeconds(delay);
//         }
//     }

//     IEnumerator ShowScoreAfterDelay(float delay = 1f)
//     {
//         yield return new WaitForSeconds(delay);
//         DisplayScore();
//     }

//     void DisplayScore()
//     {
//         mainCanvas.SetActive(false);
//         feedbackCanvas.SetActive(false);
//         scoreCanvas.SetActive(true);

//         if (scoreText == null)
//         {
//             // Log removed to avoid debugging output
//             return;
//         }

//         string feedbackMessage = score switch
//         {
//             8 => "Outstanding performance in the VR chemistry lab! Your mastery of lab safety and chemical principles is exemplary. " +
//                  "You're ready to handle experiments with precision and care. Excellent work!",
//             >= 6 => "Good effort in the VR chemistry lab, but minor errors could lead to safety risks or experimental inaccuracies. " +
//                     "Review the feedback to understand where you went wrong and ensure safer lab practices in the future.",
//             >= 4 => "Your performance in the VR chemistry lab shows some understanding, but significant gaps remain. " +
//                     "Mistakes in lab procedures or chemical knowledge could lead to serious issues. Review the material carefully to improve.",
//             _ => "This performance in the VR chemistry lab is concerning. Incorrect handling of chemicals or equipment can be dangerous. " +
//                  "Please thoroughly review the lab protocols and feedback to ensure safe and accurate practices."
//         };

//         passCanvas.SetActive(score == 8);
//         failCanvas.SetActive(score < 8);
//         failMusic.SetActive(score < 8);

//         // Fallback: Set text directly
//         scoreText.text = feedbackMessage;
//         StartCoroutine(ShowScoreWithTypewriterEffect(feedbackMessage));
//     }

//     IEnumerator ShowScoreWithTypewriterEffect(string feedbackMessage)
//     {
//         yield return StartCoroutine(TypewriterEffect(scoreText, feedbackMessage));

//         string scoreMessage = $"\nYour Score: {score} / {questions.Count}. \nYour score has been saved.";
//         yield return StartCoroutine(TypewriterEffect(scoreText, scoreText.text + scoreMessage));

//         Task<(bool, int)> saveTask = SaveData();
//         yield return new WaitUntil(() => saveTask.IsCompleted);

//         bool saveSuccess = false;
//         int newLevel = 0;
//         try
//         {
//             (saveSuccess, newLevel) = saveTask.Result;
//         }
//         catch (System.Exception)
//         {
//             // Log removed to avoid debugging output
//         }
//         yield return StartCoroutine(DisplaySaveResult(saveSuccess, newLevel));
//     }

//     async Task<(bool, int)> SaveData()
//     {
//         if (scoreText == null)
//         {
//             // Log removed to avoid debugging output
//             return (false, 0);
//         }

//         try
//         {
//             var savedData = await CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string>());
//             int currentLevel = 220211;

//             foreach (var entry in savedData)
//             {
//                 if (int.TryParse(entry.Key, out int level))
//                 {
//                     currentLevel = Mathf.Max(currentLevel, level);
//                 }
//             }

//             int newLevel = currentLevel + 1;
//             var data = new Dictionary<string, object>
//             {
//                 { newLevel.ToString(), new Dictionary<string, object>
//                     {
//                         { "score", score },
//                         { "answers", answerCorrectness },
//                         { "playerAnswers", playerAnswers.ToArray() }
//                     }
//                 }
//             };

//             await CloudSaveService.Instance.Data.Player.SaveAsync(data);
//             return (true, newLevel);
//         }
//         catch (System.Exception)
//         {
//             // Log removed to avoid debugging output
//             return (false, 0);
//         }
//     }

//     IEnumerator DisplaySaveResult(bool success, int newLevel)
//     {
//         if (scoreText == null)
//         {
//             // Log removed to avoid debugging output
//             yield break;
//         }

//         string saveMessage = success
//             ? $"\nData saved successfully with level {newLevel}"
//             : "\nError saving data. Please try again.";
//         yield return StartCoroutine(TypewriterEffect(scoreText, scoreText.text + saveMessage));
//     }

//     List<GameObject> GetFeedbackImagesForCurrentQuestion()
//     {
//         return currentQuestionIndex switch
//         {
//             0 => feedbackImagesQ1,
//             1 => feedbackImagesQ2,
//             2 => feedbackImagesQ3,
//             3 => feedbackImagesQ4,
//             4 => feedbackImagesQ5,
//             5 => feedbackImagesQ6,
//             6 => feedbackImagesQ7,
//             7 => feedbackImagesQ8,
//             _ => null
//         };
//     }
// }