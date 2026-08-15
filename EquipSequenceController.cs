using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class EquipSequenceController : MonoBehaviour
{
    [Header("Canvas References")]
    public Canvas currentCanvas;       // The canvas with the button
    public Canvas videoCanvas;         // The canvas that shows the video
    public GameObject[] models;
    public GameObject audioSourceObject;

    [Header("Models with Glow + Outline")]
    public GameObject[] glowModels;    // Drag your 3 models here

    [Header("Video Settings")]
    public VideoPlayer videoPlayer;
    public float delayBeforeVideo = 2f; // seconds to wait before showing video

    [Header("Scene to Load")]
    public string nextSceneName = "YourNextScene";

    // Called by your Button's OnClick event
    public void OnEquipButtonClicked()
    {
        StartCoroutine(EquipSequence());
    }

    private IEnumerator EquipSequence()
    {
        // 1. Switch canvas
        currentCanvas.gameObject.SetActive(false);

        // 2. Turn off glow (emission) and Outline on all 3 models
        foreach (GameObject model in glowModels)
        {
            // Disable Outline script (QuickOutline)
            Outline outline = model.GetComponentInChildren<Outline>();
            if (outline != null)
                outline.enabled = false;

            // Remove emission from all materials
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                foreach (Material mat in r.materials)
                {
                    mat.DisableKeyword("_EMISSION");
                }
            }
        }
        foreach (GameObject model in models)
        {
            model.SetActive(false); // Optionally hide the models entirely
        }
        // 3. Wait before showing video
        yield return new WaitForSeconds(delayBeforeVideo);
        audioSourceObject.SetActive(false); // Stop audio if needed
        // 4. Show video canvas and play
        videoCanvas.gameObject.SetActive(true);
        videoPlayer.Play();

        // 5. Wait for video to finish, then load next scene
        // Using loopPointReached event is cleaner than polling
        bool videoEnded = false;
        videoPlayer.loopPointReached += _ => videoEnded = true;

        yield return new WaitUntil(() => videoEnded);

        SceneManager.LoadScene(nextSceneName);
    }
}