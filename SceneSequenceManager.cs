using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class SceneSequenceManager : MonoBehaviour
{
    [Header("--- INTRO VIDEO ---")]
    public Canvas introVideoCanvas;
    public VideoPlayer introVideoPlayer;

    [Header("--- REVEAL AFTER INTRO ---")]
    public Canvas mainCanvas;
    public GameObject[] objectsToReveal;  // drag anything here — models, buttons, etc

    void Start()
    {
        introVideoCanvas.gameObject.SetActive(true);
        mainCanvas.gameObject.SetActive(false);

        foreach (GameObject obj in objectsToReveal)
            obj.SetActive(false);

        StartCoroutine(PlayIntroThenReveal());
    }

    // private IEnumerator PlayIntroThenReveal()
    // {
    //     bool ended = false;
    //     introVideoPlayer.loopPointReached += _ => ended = true;
    //     introVideoPlayer.Play();

    //     yield return new WaitUntil(() => ended);

    //     introVideoCanvas.gameObject.SetActive(false);
    //     mainCanvas.gameObject.SetActive(true);

    //     foreach (GameObject obj in objectsToReveal)
    //         obj.SetActive(true);
    //         yield return null;  // just to ensure the loop completes before any other code runs
    // }
    private IEnumerator PlayIntroThenReveal()
    {
        bool ended = false;
        introVideoPlayer.loopPointReached += _ => ended = true;
        introVideoPlayer.Play();

        yield return new WaitUntil(() => ended);

        introVideoPlayer.Stop();
        introVideoPlayer.targetTexture?.Release();
        introVideoCanvas.gameObject.SetActive(false);

        yield return null; // let VideoPlayer release this frame

        mainCanvas.gameObject.SetActive(true);

        foreach (GameObject obj in objectsToReveal)
        {
            obj.SetActive(true);
            yield return null; // one frame between each object
        }
    }
}