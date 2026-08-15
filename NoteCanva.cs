using UnityEngine;
using UnityEngine.UI;

public class NoteCanvas : MonoBehaviour
{
    [Header("UI")]
    public GameObject noteCanvas;
    public Button closeButton;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip voiceNote;

    void Start()
    {
        noteCanvas.SetActive(false);
        closeButton.onClick.AddListener(CloseNote);
    }

    public void OpenNote()
    {
        noteCanvas.SetActive(true);
        if (voiceNote && audioSource)
            audioSource.PlayOneShot(voiceNote);
    }

    public void CloseNote()
    {
        noteCanvas.SetActive(false);
        if (audioSource && audioSource.isPlaying)
            audioSource.Stop();
    }
}