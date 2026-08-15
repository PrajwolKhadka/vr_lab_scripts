// using UnityEngine;
// using UnityEngine.Video;

// public class ButtonManager : MonoBehaviour
// {
//     public VideoPlayer videoPlayer2;
//     public Canvas buttonCanvas;

//     void Start()
//     {
//         buttonCanvas.gameObject.SetActive(false);
//         videoPlayer2.loopPointReached += OnVideo2Finished;
//     }

//     void OnVideo2Finished(VideoPlayer vp)
//     {
//         Debug.Log("Enabling buttonCanvas");
//         buttonCanvas.gameObject.SetActive(true);
//         Debug.Log("buttonCanvas enabled at: " + buttonCanvas.transform.position);
//     }
// }

using UnityEngine;
using UnityEngine.Video;

public class ButtonManager : MonoBehaviour
{
    public VideoPlayer videoPlayer2;
    public Canvas buttonCanvas;
    public GameObject laser; // Add reference to the laser GameObject

    void Start()
    {
        buttonCanvas.gameObject.SetActive(false);
        laser.gameObject.SetActive(false); // Disable laser initially
        videoPlayer2.loopPointReached += OnVideo2Finished;
    }

    void OnVideo2Finished(VideoPlayer vp)
    {
        Debug.Log("Enabling buttonCanvas and laser");
        buttonCanvas.gameObject.SetActive(true);
        laser.gameObject.SetActive(true); // Enable laser when buttonCanvas is shown
        Debug.Log("buttonCanvas and laser enabled at: " + buttonCanvas.transform.position);
    }
}