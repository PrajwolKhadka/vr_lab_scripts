using UnityEngine;
using UnityEngine.Video;

public class MicroscopeExperiment : MonoBehaviour
{
    [Header("Petri Dish")]
    public GameObject petriDishOnTable;
    public GameObject petriDishInHand;

    [Header("Microscope")]
    public VideoPlayer videoPlayer;
    public GameObject videoScreen;

    // State
    private bool _holding = false;
    private bool _dishPlaced = false;

    void Start()
    {
        petriDishInHand.SetActive(false);
        videoScreen.SetActive(false);
    }

    public void OnPickUpDish()
    {
        if (_holding || _dishPlaced) return;
        petriDishOnTable.SetActive(false);
        petriDishInHand.SetActive(true);
        _holding = true;
    }

    public void OnPlaceDish()
    {
        if (!_holding) return;
        petriDishInHand.SetActive(false);
        _holding = false;
        _dishPlaced = true;
    }

    public void OnClickMicroscope()
    {
        if (!_dishPlaced) return;
        videoScreen.SetActive(true);
        videoPlayer.Play();
    }

    public void OnExitVideo()
    {
        videoPlayer.Stop();
        videoScreen.SetActive(false);
        petriDishOnTable.SetActive(true);
        _holding = false;
        _dishPlaced = false;
    }
}