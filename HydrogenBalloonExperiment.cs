using UnityEngine;
using System.Collections;

public class HydrogenBalloonExperiment : MonoBehaviour
{
    [Header("Controller")]
    public GameObject controllerModel;

    [Header("Balloon")]
    public GameObject balloonInHand;
    public GameObject balloonOnStand;

    [Header("Flame Thrower")]
    public GameObject flameThrowerInHand;
    public GameObject flameAnimation;

    [Header("Explosion")]
    public GameObject explosionEffect;

    [Header("UI")]
    public GameObject startButton;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip explosionSound;

    [Header("Flame Sound")]
    public AudioSource audioSource1;
    public AudioClip flameSound;

    [Header("Timing")]
    public float pauseBeforeFlame = 2f;
    public float resetDelay = 3f;

    public static bool needsReset = false;
    private bool _experimentRunning = false;
    private bool _balloonPlaced = false;

    void Start()
    {
        ResetExperiment();
    }

    public void StartExperiment()
    {
        if (_experimentRunning) return;
        _experimentRunning = true;
        startButton.SetActive(false);
        controllerModel.SetActive(false);
        balloonInHand.SetActive(true);
    }

    // Called when BalloonInHand touches BalloonStand
    public void OnPlaceBalloon()
    {
        if (!balloonInHand.activeSelf || _balloonPlaced) return;
        _balloonPlaced = true;

        balloonInHand.SetActive(false);
        balloonOnStand.SetActive(true);
        controllerModel.SetActive(true);

        StartCoroutine(GiveFlameThrowerAfterDelay());
    }

    IEnumerator GiveFlameThrowerAfterDelay()
    {
        yield return new WaitForSeconds(pauseBeforeFlame);
        controllerModel.SetActive(false);
        flameThrowerInHand.SetActive(true);
        flameAnimation.SetActive(true);

        if (flameSound && audioSource1)
        {
            audioSource1.clip = flameSound;
            audioSource1.loop = true;
            audioSource1.Play();
        }
    }

    // Called when FlameThrowerInHand touches BalloonOnStand
    public void OnFlameTouchBalloon()
    {
        if (!flameThrowerInHand.activeSelf) return;

        flameThrowerInHand.SetActive(false);
        flameAnimation.SetActive(false);
        balloonOnStand.SetActive(false);

        if (audioSource1 != null && audioSource1.isPlaying)
            audioSource1.Stop();

        explosionEffect.SetActive(true);
        if (explosionSound) audioSource.PlayOneShot(explosionSound);

        controllerModel.SetActive(true);

        StartCoroutine(ResetAfterDelay());
    }

    IEnumerator ResetAfterDelay()
    {
        yield return new WaitForSeconds(resetDelay);
        ResetExperiment();
    }

    void ResetExperiment()
    {
        controllerModel.SetActive(true);
        balloonInHand.SetActive(false);
        balloonOnStand.SetActive(false);
        flameThrowerInHand.SetActive(false);
        flameAnimation.SetActive(false);
        explosionEffect.SetActive(false);
        startButton.SetActive(true);
        _experimentRunning = false;
        _balloonPlaced = false;

        if (audioSource1 != null && audioSource1.isPlaying)
            audioSource1.Stop();
    }

#if UNITY_EDITOR
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) StartExperiment();
        if (Input.GetKeyDown(KeyCode.Alpha2)) OnPlaceBalloon();
        if (Input.GetKeyDown(KeyCode.Alpha3)) OnFlameTouchBalloon();
    }
#endif
}