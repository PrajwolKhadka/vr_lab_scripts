using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

public class VRVideoPlayback : MonoBehaviour
{
    public VideoPlayer videoPlayer1;
    public VideoPlayer videoPlayer2;
    public RawImage videoDisplay1;
    public RawImage videoDisplay2;
    public VideoClip videoClip1;
    public VideoClip videoClip2;

    void Start()
    {
        Debug.Log("Starting video sequence");
        videoPlayer2.gameObject.SetActive(false);
        videoDisplay2.gameObject.SetActive(false);
        videoPlayer1.loopPointReached += OnVideo1Finished;
        videoPlayer1.clip = videoClip1;
        videoPlayer1.Play();
        Debug.Log("Playing video 1: " + (videoClip1 != null ? videoClip1.name : "null"));
    }

    void OnVideo1Finished(VideoPlayer vp)
    {
        Debug.Log("Video 1 finished, switching to video 2");
        videoPlayer1.gameObject.SetActive(false);
        videoDisplay1.gameObject.SetActive(false);
        videoPlayer2.gameObject.SetActive(true);
        videoDisplay2.gameObject.SetActive(true);
        videoPlayer2.loopPointReached += OnVideo2Finished;
        videoPlayer2.clip = videoClip2;
        videoPlayer2.Play();
        Debug.Log("Playing video 2: " + (videoClip2 != null ? videoClip2.name : "null"));
    }

    void OnVideo2Finished(VideoPlayer vp)
    {
        Debug.Log("Video 2 finished");
        videoPlayer2.gameObject.SetActive(false);
        videoDisplay2.gameObject.SetActive(false);
    }
}