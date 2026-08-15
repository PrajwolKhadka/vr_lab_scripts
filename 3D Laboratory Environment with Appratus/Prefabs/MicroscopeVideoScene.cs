using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class MicroscopeVideoScene : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public VideoClip videoClip;

    void Start()
    {
        videoPlayer.clip = videoClip;
        videoPlayer.Play();
    }
    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.Three)) // Y button
        {
            OnExitVideo();
        }
    }
    public void OnExitVideo()
    {
        videoPlayer.Stop();
        SceneManager.LoadScene("Laboratory Scene 5");
    }
}