using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DoorExit : MonoBehaviour
{
    [Header("Confirmation UI")]
    public GameObject confirmationCanvas;
    public Button yesButton;
    public Button noButton;

    [Header("Scene")]
    public string sceneToLoad = "YourSceneName";

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip elephantSound;

    void Start()
    {
        confirmationCanvas.SetActive(false);
        yesButton.onClick.AddListener(OnYes);
        noButton.onClick.AddListener(OnNo);
    }

    public void OnDoorClick()
    {
        confirmationCanvas.SetActive(true);
        if (elephantSound && audioSource)
            audioSource.PlayOneShot(elephantSound);
    }

    void OnYes()
    {
        confirmationCanvas.SetActive(false);
        SceneManager.LoadScene(sceneToLoad);
    }

    void OnNo()
    {
        confirmationCanvas.SetActive(false);
    }
}