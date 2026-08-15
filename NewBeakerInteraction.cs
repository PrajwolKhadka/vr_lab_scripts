using UnityEngine;

public class NewBeakerInteraction : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip touchSound;
    public AudioClip sizzleSound;

    public GameObject initialEffect;
    public GameObject sizzleEffect;

    private bool isInteracting = false;
    private ExperimentManager experimentManager;

    void Start()
    {
        if (initialEffect != null) initialEffect.SetActive(false);
        if (sizzleEffect != null) sizzleEffect.SetActive(false);

        experimentManager = FindObjectOfType<ExperimentManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ChinaDish") && !isInteracting)
        {
            isInteracting = true;
            PlayTouchInteraction();
        }
    }

    void PlayTouchInteraction()
    {
        if (audioSource != null && touchSound != null)
            audioSource.PlayOneShot(touchSound);

        if (initialEffect != null)
            initialEffect.SetActive(true);

        Invoke("TriggerSizzle", 2f);
    }

    void TriggerSizzle()
    {
        if (initialEffect != null) initialEffect.SetActive(false);

        if (audioSource != null && sizzleSound != null)
            audioSource.PlayOneShot(sizzleSound);

        if (sizzleEffect != null)
            sizzleEffect.SetActive(true);

        if (sizzleSound != null)
        {
            Invoke("FinishExperiment", sizzleSound.length);
        }
    }

    void FinishExperiment()
    {
        if (sizzleEffect != null)
            sizzleEffect.SetActive(false);

        isInteracting = false;

        // Notify manager to end experiment
        if (experimentManager != null)
            experimentManager.EndCurrentExperiment();
    }
}