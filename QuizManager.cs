using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;

public class QuizManager : MonoBehaviour
{
    [Header("Canvas Panels")]
    public GameObject questionPanel;
    public GameObject feedbackPanel;
    public GameObject scorePanel;

    [Header("Loading")]
    public GameObject loadingPanel;
    public GameObject resultPanel;
    public TMP_Text loadingText;

    [Header("Question UI")]
    public TMP_Text questionText;
    public Button repeatAudioButton;
    public Button[] optionButtons;
    public TMP_Text[] optionTexts;

    [Header("Feedback UI")]
    public TMP_Text feedbackText;
    public Button nextButton;

    [Header("Score UI")]
    public TMP_Text scoreText;
    public TMP_Text aiMessageText;
    public TMP_Text submitStatusText;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip[] questionAudioClips;
    public AudioClip correctSound;
    public AudioClip wrongSound;

    [Header("API")]
    public string apiUrl = "http://192.168.1.109:8000/api/submit-result/";
    // public string apiUrl = "http://maanak-vrlp.onrender.com/api/submit-result/";


    // Colors
    public Color normalColor = new Color32(4, 20, 63, 255);
    private Color correctColor = Color.green;
    private Color wrongColor = Color.red;

    // State
    private List<QuizQuestion> questions = new List<QuizQuestion>();
    private int currentIndex = 0;
    private int score = 0;
    private int[] answerCorrectness;
    private List<int> playerAnswers = new List<int>();

    void Start()
    {
        SetupQuestions();
        answerCorrectness = new int[questions.Count];

        questionPanel.SetActive(true);
        feedbackPanel.SetActive(false);
        scorePanel.SetActive(false);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            optionButtons[i].onClick.AddListener(() => OnOptionSelected(index));
        }

        repeatAudioButton.onClick.AddListener(RepeatQuestion);
        nextButton.onClick.AddListener(OnNextClicked);

        SetupAndSignIn();
        LoadQuestion(0);
    }

    void SetupQuestions()
    {
        questions = new List<QuizQuestion>
        {
            new QuizQuestion(
                "What happens when a hydrogen-filled balloon touches fire?",
                new string[] {
                    "The balloon melts slowly",
                    "The hydrogen reacts with oxygen causing an explosive combustion",
                    "The balloon floats higher",
                    "Nothing happens"
                },
                1,
                new string[] {
                    "Incorrect — hydrogen is highly flammable, it doesn't just melt.",
                    "Correct! Hydrogen rapidly reacts with oxygen, releasing energy as a bright flash and loud pop.",
                    "Incorrect — fire ignites hydrogen, it doesn't make it float.",
                    "Incorrect — hydrogen is extremely reactive with fire."
                }
            ),
            new QuizQuestion(
                "What is produced when hydrogen burns in the balloon explosion?",
                new string[] {
                    "Carbon dioxide and ash",
                    "Oxygen and nitrogen",
                    "Water vapor and energy",
                    "Salt and smoke"
                },
                2,
                new string[] {
                    "Incorrect — carbon dioxide comes from carbon burning, not hydrogen.",
                    "Incorrect — oxygen is consumed, not produced.",
                    "Correct! 2H2 + O2 → 2H2O. The product is water vapor along with heat and light energy.",
                    "Incorrect — salt requires an acid-base reaction, not combustion."
                }
            ),
            new QuizQuestion(
                "Why is lemon juice invisible when written on paper?",
                new string[] {
                    "It contains a special invisible dye",
                    "It is colorless and dries clear on paper",
                    "It reacts with paper to become transparent",
                    "It evaporates before you can see it"
                },
                1,
                new string[] {
                    "Incorrect — there is no special dye, it is simply a weak acid.",
                    "Correct! Lemon juice is colorless and dries clear, making it an ideal invisible ink.",
                    "Incorrect — no chemical reaction makes it transparent, it is naturally clear.",
                    "Incorrect — the juice stays on the paper, it just dries clear."
                }
            ),
            new QuizQuestion(
                "What causes the hidden lemon juice message to appear when held over a flame?",
                new string[] {
                    "The paper absorbs heat and turns yellow",
                    "The flame light makes the writing visible",
                    "The citric acid oxidizes and carbonizes turning brown",
                    "The water in the juice evaporates revealing ink"
                },
                2,
                new string[] {
                    "Incorrect — the paper itself doesn't selectively yellow only where the writing is.",
                    "Incorrect — light alone doesn't reveal the message.",
                    "Correct! Heat causes citric acid to oxidize and carbonize. Carbon turns brown, burning the message into view.",
                    "Incorrect — evaporation of water alone doesn't create the visible brown marks."
                }
            ),
            new QuizQuestion(
                "Why does potassium nitrate dissolve so well in water at 100°C?",
                new string[] {
                    "Heat breaks down KNO3 into smaller pieces",
                    "High temperature increases solubility allowing more to dissolve",
                    "The water becomes heavier at high temperatures",
                    "KNO₃ melts into the water at 100°C"
                },
                1,
                new string[] {
                    "Incorrect — KNO3 doesn't break down, it dissolves as ions.",
                    "Correct! Solubility of KNO3 increases sharply with temperature, so much more dissolves at 100°C.",
                    "Incorrect — water actually becomes less dense when heated.",
                    "Incorrect — KNO3 doesn't melt into water, it dissolves ionically."
                }
            ),
            new QuizQuestion(
                "What happens to KNO3 ions as the hot solution cools down?",
                new string[] {
                    "They evaporate with the water",
                    "They remain dissolved permanently",
                    "They bond together forming needle-like crystals",
                    "They turn into a gas and escape"
                },
                2,
                new string[] {
                    "Incorrect — ions don't evaporate, only water does.",
                    "Incorrect — as temperature drops, solubility drops sharply so excess ions can't stay dissolved.",
                    "Correct! Excess KNO3 ions bond into an orthorhombic ionic lattice forming beautiful needle-like crystals.",
                    "Incorrect — KNO3 doesn't become a gas at these temperatures."
                }
            ),
            new QuizQuestion(
                "What is formed when sodium metal reacts with water?",
                new string[] {
                    "Sodium chloride and oxygen",
                    "Sodium hydroxide and hydrogen gas",
                    "Sodium oxide and carbon dioxide",
                    "Salt water and nitrogen gas"
                },
                1,
                new string[] {
                    "Incorrect — chloride comes from chlorine, which is not present here.",
                    "Correct! 2Na + 2H2O → 2NaOH + H2↑ + Heat. Sodium hydroxide and hydrogen gas are the products.",
                    "Incorrect — no carbon is involved in this reaction.",
                    "Incorrect — nitrogen is not produced or involved in this reaction."
                }
            ),
            new QuizQuestion(
                "Why does sodium form a rolling silver ball on water before exploding?",
                new string[] {
                    "Sodium is magnetic and spins on water",
                    "The extreme heat melts the sodium as it reacts",
                    "Sodium floats because it is lighter than water",
                    "Water pressure pushes sodium into a ball shape"
                },
                1,
                new string[] {
                    "Incorrect — sodium is not magnetic.",
                    "Correct! The intense heat generated by the reaction instantly melts the sodium, forming a rolling molten silver ball before the hydrogen ignites.",
                    "Incorrect — while sodium does float, that alone doesn't explain the ball shape.",
                    "Incorrect — water pressure doesn't shape sodium."
                }
            ),
            new QuizQuestion(
                "What causes the bright yellow flame during the sodium water reaction?",
                new string[] {
                    "The water burning",
                    "The sodium hydroxide glowing",
                    "The hydrogen gas igniting",
                    "Sodium burning — sodium produces a characteristic yellow flame"
                },
                3,
                new string[] {
                    "Incorrect — water doesn't burn.",
                    "Incorrect — sodium hydroxide doesn't glow.",
                    "Incorrect — hydrogen burns with a pale blue flame, not yellow.",
                    "Correct! Sodium produces a characteristic bright yellow flame when it burns — this is its emission spectrum."
                }
            ),
            new QuizQuestion(
                "Which safety precaution is most important when working with sodium metal?",
                new string[] {
                    "Wear sunglasses to protect from yellow light",
                    "Keep sodium away from water and store it in oil",
                    "Always add sodium to large amounts of water to dilute it",
                    "Heat the sodium before adding it to water"
                },
                1,
                new string[] {
                    "Incorrect — eye protection is important but sunglasses are not the right type.",
                    "Correct! Sodium reacts violently with water so it must be kept away from moisture and stored submerged in oil to prevent accidental reaction.",
                    "Incorrect — adding more water makes the reaction more violent and dangerous.",
                    "Incorrect — heating sodium before adding it to water would make the explosion far worse."
                }
            ),
        };
    }

    void LoadQuestion(int index)
    {
        if (index >= questions.Count) return;

        QuizQuestion q = questions[index];
        questionText.text = $"Q{index + 1}: {q.questionText}";

        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionTexts[i].text = q.options[i];
            optionButtons[i].GetComponent<Image>().color = normalColor;
            optionButtons[i].interactable = true;
        }

        if (questionAudioClips != null && index < questionAudioClips.Length && questionAudioClips[index] != null)
            audioSource.PlayOneShot(questionAudioClips[index]);
    }

    void RepeatQuestion()
    {
        if (questionAudioClips != null && currentIndex < questionAudioClips.Length && questionAudioClips[currentIndex] != null)
        {
            audioSource.Stop();
            audioSource.PlayOneShot(questionAudioClips[currentIndex]);
        }
    }

    void OnOptionSelected(int optionIndex)
    {
        QuizQuestion q = questions[currentIndex];
        playerAnswers.Add(optionIndex);

        foreach (var btn in optionButtons)
            btn.interactable = false;

        if (optionIndex == q.correctAnswerIndex)
        {
            optionButtons[optionIndex].GetComponent<Image>().color = correctColor;
            if (correctSound) audioSource.PlayOneShot(correctSound);
            score++;
            answerCorrectness[currentIndex] = 1;
        }
        else
        {
            optionButtons[optionIndex].GetComponent<Image>().color = wrongColor;
            optionButtons[q.correctAnswerIndex].GetComponent<Image>().color = correctColor;
            if (wrongSound) audioSource.PlayOneShot(wrongSound);
            answerCorrectness[currentIndex] = 0;
        }

        StartCoroutine(ShowFeedbackAfterDelay(q.feedback[optionIndex]));
    }

    IEnumerator ShowFeedbackAfterDelay(string feedback)
    {
        yield return new WaitForSeconds(1.5f);
        questionPanel.SetActive(false);
        feedbackPanel.SetActive(true);
        feedbackText.text = feedback;
    }

    void OnNextClicked()
    {
        feedbackPanel.SetActive(false);
        currentIndex++;

        if (currentIndex < questions.Count)
        {
            questionPanel.SetActive(true);
            LoadQuestion(currentIndex);
        }
        else
        {
            ShowScorePanel();
        }
    }

    void ShowScorePanel()
    {
        scorePanel.SetActive(true);
        loadingPanel.SetActive(true);
        resultPanel.SetActive(false);
        StartCoroutine(SubmitResults());
    }

    IEnumerator SubmitResults()
{
    StartCoroutine(AnimateLoadingText());
    yield return StartCoroutine(SaveToCloud());

    var payload = new ResultPayload
    {
        student_name = "Unknown",
        score = score,
        total_questions = questions.Count,
        player_answers = playerAnswers.ToArray(),
        answer_correctness = answerCorrectness
    };

    string json = JsonUtility.ToJson(payload);
    byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);

    // Remove "using" keyword — causes issues in coroutines on Android
    UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");
    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
    request.downloadHandler = new DownloadHandlerBuffer();
    request.SetRequestHeader("Content-Type", "application/json");
    request.timeout = 60;

    yield return request.SendWebRequest();

    loadingPanel.SetActive(false);
    resultPanel.SetActive(true);

    if (request.result == UnityWebRequest.Result.Success)
    {
        var response = JsonUtility.FromJson<ApiResponse>(request.downloadHandler.text);
        scoreText.text = $"Your Score: {score} / {questions.Count}";
        aiMessageText.text = response.ai_vr_message;
        submitStatusText.text = "Returning to menu in 7 seconds...";
    }
    else
    {
        Debug.LogError($"Request failed: {request.error} | Code: {request.responseCode}");
        scoreText.text = $"Your Score: {score} / {questions.Count}";
        aiMessageText.text = score >= 7 ? "Excellent work in the VR Chemistry Lab!" : "Keep practicing to improve your chemistry skills!";
        submitStatusText.text = "Returning to menu in 15 seconds...";
    }

    request.Dispose();
    yield return new WaitForSeconds(15f);
    UnityEngine.SceneManagement.SceneManager.LoadScene("DEMO_MENU");
}

    IEnumerator AnimateLoadingText()
    {
        string[] dots = { ".", "..", "..." };
        int i = 0;
        while (loadingPanel.activeSelf)
        {
            loadingText.text = "Generating your insights" + dots[i % 3];
            i++;
            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator SaveToCloud()
    {
        try
        {
            string uniqueId = System.DateTime.UtcNow.Ticks.ToString();
            var data = new Dictionary<string, object>
            {
                { uniqueId, new Dictionary<string, object>
                    {
                        { "score", score },
                        { "answers", answerCorrectness },
                        { "playerAnswers", playerAnswers.ToArray() }
                    }
                }
            };
            CloudSaveService.Instance.Data.ForceSaveAsync(data);
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Cloud save error: " + ex.Message);
        }
        yield return null;
    }

    async void SetupAndSignIn()
    {
        try
        {
            await UnityServices.InitializeAsync();
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Unity Services error: " + ex.Message);
        }
    }

#if UNITY_EDITOR
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) OnOptionSelected(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) OnOptionSelected(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) OnOptionSelected(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) OnOptionSelected(3);
        if (Input.GetKeyDown(KeyCode.N)) OnNextClicked();
    }
#endif
}

[System.Serializable]
public class QuizQuestion
{
    public string questionText;
    public string[] options;
    public int correctAnswerIndex;
    public string[] feedback;

    public QuizQuestion(string q, string[] opts, int correct, string[] fb)
    {
        questionText = q;
        options = opts;
        correctAnswerIndex = correct;
        feedback = fb;
    }
}

[System.Serializable]
class ResultPayload
{
    public string student_name;
    public int score;
    public int total_questions;
    public int[] player_answers;
    public int[] answer_correctness;
}

[System.Serializable]
class ApiResponse
{
    public string ai_vr_message;
    public string performance_level;
    public float accuracy;
}