using UnityEngine;
using UnityEngine.Video;

public class CanvasManager : MonoBehaviour
{
    public GameObject canvasA;
    public GameObject canvasB;

    public GameObject objectA;
    public GameObject objectA1;
    public GameObject objectB;

    public VideoPlayer videoPlayer;

    public void ShowVideoCanvas()
    {
        // Canvas Toggle
        canvasA.SetActive(false);
        canvasB.SetActive(true);

        // GameObject Toggle
        objectA.SetActive(false);
        objectA1.SetActive(false);
        objectB.SetActive(true);

        // Play video (optional)
        if (videoPlayer != null)
        {
            videoPlayer.Play();
        }
    }
}
