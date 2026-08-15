using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class CrystallizationExperiment : MonoBehaviour
{
    [Header("Controller")]
    public GameObject controllerModel;

    [Header("Hand Objects")]
    public GameObject kno3InHand;
    public GameObject waterInHand;
    public GameObject petriDishInHand;

    [Header("Table Objects")]
    public GameObject petriDishOnTable;

    [Header("UI")]
    public GameObject startButton;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pourSound;
    public float pourSoundDuration = 5f; // set this to your audio length

    public static bool needsReset = false;
    private bool _experimentRunning = false;
    private bool _isPouring = false;

    void Start()
    {
        if (needsReset)
        {
            needsReset = false;
            ResetExperiment();
        }
        else
        {
            kno3InHand.SetActive(false);
            waterInHand.SetActive(false);
            petriDishInHand.SetActive(false);
            controllerModel.SetActive(true);
            startButton.SetActive(true);
        }
    }

    public void StartExperiment()
    {
        if (_experimentRunning) return;
        _experimentRunning = true;
        startButton.SetActive(false);
        controllerModel.SetActive(false);
        kno3InHand.SetActive(true);
    }

    public void OnPourKNO3()
    {
        if (!kno3InHand.activeSelf || _isPouring) return;
        StartCoroutine(PourKNO3Sequence());
    }

    IEnumerator PourKNO3Sequence()
    {
        _isPouring = true;
        if (pourSound) audioSource.PlayOneShot(pourSound);
        yield return new WaitForSeconds(pourSoundDuration);
        kno3InHand.SetActive(false);
        waterInHand.SetActive(true);
        _isPouring = false;
    }

    public void OnPourWater()
    {
        if (!waterInHand.activeSelf || _isPouring) return;
        StartCoroutine(PourWaterSequence());
    }

    IEnumerator PourWaterSequence()
    {
        _isPouring = true;
        if (pourSound) audioSource.PlayOneShot(pourSound);
        yield return new WaitForSeconds(pourSoundDuration);
        waterInHand.SetActive(false);
        petriDishOnTable.SetActive(false);
        petriDishInHand.SetActive(true);
        _isPouring = false;
    }

    public void OnClickMicroscope()
    {
        if (!petriDishInHand.activeSelf) return;
        petriDishInHand.SetActive(false);
        controllerModel.SetActive(true);
        needsReset = true;
        SceneManager.LoadScene("Laboratory Scene 8");
    }

    void ResetExperiment()
    {
        controllerModel.SetActive(true);
        kno3InHand.SetActive(false);
        waterInHand.SetActive(false);
        petriDishInHand.SetActive(false);
        petriDishOnTable.SetActive(true);
        startButton.SetActive(true);
        _experimentRunning = false;
        _isPouring = false;
    }

#if UNITY_EDITOR
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) StartExperiment();
        if (Input.GetKeyDown(KeyCode.Alpha2)) OnPourKNO3();
        if (Input.GetKeyDown(KeyCode.Alpha3)) OnPourWater();
        if (Input.GetKeyDown(KeyCode.Alpha4)) OnClickMicroscope();
    }
#endif
}