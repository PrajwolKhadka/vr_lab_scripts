using UnityEngine;
using System.Collections;

public class EvaporationExperiment : MonoBehaviour
{
    [Header("Scene References")]
    public GameObject beakerLiquidObject;
    public GameObject saltObject;
    public GameObject finalDishWithSalt;

    [Header("Tools")]
    public GameObject chinaDishObject;
    public GameObject matchStickObject;

    [Header("Burner & Flame")]
    public GameObject flameObject;

    [Header("Effects")]
    public GameObject[] beakerEffects;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip chinaTouchSound;
    public AudioClip burnerSound;
    public AudioClip flameSound;

    private bool experimentRunning = false;
    private bool flameLit = false;

    // Called by BeakerTrigger
    public void StartEvaporation()
    {
        if (!experimentRunning)
        {
            Debug.Log("Starting Evaporation Sequence...");
            experimentRunning = true;
            StartCoroutine(HandleEvaporationSequence());
        }
    }

    // Called by BurnerTrigger
    public void ActivateFlame()
    {
        if (!flameLit)
        {
            Debug.Log("Flame Activated!");
            flameLit = true;
            flameObject.SetActive(true);

            audioSource.PlayOneShot(flameSound);

            // Optional: loop boiling sound
            audioSource.clip = burnerSound;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    IEnumerator HandleEvaporationSequence()
    {
        // Sound + visual
        audioSource.PlayOneShot(chinaTouchSound);
        beakerLiquidObject.GetComponent<Renderer>().material.color = Color.blue;

        // Replace china dish with matchstick
        chinaDishObject.SetActive(false);
        matchStickObject.SetActive(true);

        // Wait for flame
        yield return new WaitUntil(() => flameLit);

        // Effects appear
        yield return new WaitForSeconds(3f);
        foreach (var effect in beakerEffects)
            effect.SetActive(true);

        // Show salt
        yield return new WaitForSeconds(6f);
        beakerLiquidObject.SetActive(false);
        saltObject.SetActive(true);
        audioSource.Stop();
        foreach (var effect in beakerEffects)
            effect.SetActive(false);
        // Move salt to final dish
        yield return new WaitForSeconds(2f);
        saltObject.SetActive(false);
        finalDishWithSalt.SetActive(true);

        // Reset everything
        yield return new WaitForSeconds(6f);
        ResetExperiment();
    }

    void ResetExperiment()
    {
        Debug.Log("Resetting Experiment...");

        beakerLiquidObject.SetActive(true);
        beakerLiquidObject.GetComponent<Renderer>().material.color = Color.green;

        flameObject.SetActive(false);
        chinaDishObject.SetActive(true);
        matchStickObject.SetActive(false);
        saltObject.SetActive(false);
        finalDishWithSalt.SetActive(false);

        foreach (var effect in beakerEffects)
            effect.SetActive(false);

        audioSource.Stop();
        audioSource.loop = false;

        experimentRunning = false;
        flameLit = false;
    }
}
