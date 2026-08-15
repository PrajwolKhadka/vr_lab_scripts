// using UnityEngine;

// public class BeakerInteraction : MonoBehaviour
// {
//     public AudioSource audioSource;        // Assign the AudioSource on the beaker
//     public AudioClip touchSound;           // Assign the first sound (e.g., clink)
//     public AudioClip sizzleSound;          // Assign the second sound (e.g., sizzle)
//     public GameObject initialEffect;       // Assign the child initial effect
//     public GameObject sizzleEffect;        // Assign the child sizzling effect
//     private bool isInteracting = false;

//     void Start()
//     {
//         // Ensure effects are disabled (already set in Hierarchy, but as a backup)
//         if (initialEffect != null) initialEffect.SetActive(false);
//         if (sizzleEffect != null) sizzleEffect.SetActive(false);
//     }

//     void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("RightDropper") && !isInteracting)
//         {
//             isInteracting = true;
//             PlayTouchInteraction();
//         }
//     }

//     void PlayTouchInteraction()
//     {
//         // Play first sound and show initial effect
//         if (audioSource != null && touchSound != null)
//         {
//             audioSource.PlayOneShot(touchSound);
//         }
//         if (initialEffect != null)
//         {
//             initialEffect.SetActive(true);
//         }
        
//         // Delay the second sound and effect
//         Invoke("TriggerSizzle", 2f); // 2-second delay (adjust as needed)
//     }

//     void TriggerSizzle()
//     {
//         // Play second sound and show sizzling effect
//         if (audioSource != null && sizzleSound != null)
//         {
//             audioSource.PlayOneShot(sizzleSound);
//         }
//         if (sizzleEffect != null)
//         {
//             sizzleEffect.SetActive(true);
//         }

//         // Hide sizzling effect when sound finishes
//         if (sizzleSound != null && audioSource != null)
//         {
//             float soundLength = sizzleSound.length;
//             Invoke("HideSizzleEffect", soundLength);
//         }
//     }

//     void HideSizzleEffect()
//     {
//         if (sizzleEffect != null)
//         {
//             sizzleEffect.SetActive(false);
//         }
//         isInteracting = false; // Reset for next interaction
//     }
// }


// // using UnityEngine;

// // public class BeakerInteraction : MonoBehaviour
// // {
// //     public AudioSource audioSource;        // Assign the single AudioSource (leave clip empty)
// //     public AudioClip touchSound;           // Assign the first sound (e.g., clink)
// //     public AudioClip sizzleSound;          // Assign the second sound (e.g., sizzle)
// //     public GameObject initialEffect;       // Assign the child initial effect
// //     public GameObject sizzleEffect;        // Assign the child sizzling effect
// //     private bool isInteracting = false;

// //     void Start()
// //     {
// //         // Ensure effects are disabled
// //         if (initialEffect != null) initialEffect.SetActive(false);
// //         if (sizzleEffect != null) sizzleEffect.SetActive(false);
// //     }

// //     void OnTriggerEnter(Collider other)
// //     {
// //         if (other.CompareTag("ChinaDish") && !isInteracting)
// //         {
// //             isInteracting = true;
// //             PlayTouchInteraction();
// //         }
// //     }

// //     void PlayTouchInteraction()
// //     {
// //         // Play first sound and show initial effect
// //         if (audioSource != null && touchSound != null)
// //         {
// //             audioSource.clip = touchSound;    // Assign the clip
// //             audioSource.Play();               // Play the sound
// //         }
// //         if (initialEffect != null)
// //         {
// //             initialEffect.SetActive(true);
// //         }

// //         // Delay the second sound and effect
// //         Invoke("TriggerSizzle", 2f); // 2-second delay (adjust as needed)
// //     }

// //     void TriggerSizzle()
// //     {
// //         // Play second sound and show sizzling effect
// //         if (audioSource != null && sizzleSound != null)
// //         {
// //             audioSource.clip = sizzleSound;   // Assign the clip
// //             audioSource.Play();               // Play the sound
// //         }
// //         if (sizzleEffect != null)
// //         {
// //             sizzleEffect.SetActive(true);
// //         }

// //         // Hide sizzling effect when sound finishes
// //         if (sizzleSound != null && audioSource != null)
// //         {
// //             float soundLength = sizzleSound.length;
// //             Invoke("HideSizzleEffect", soundLength);
// //         }
// //     }

// //     void HideSizzleEffect()
// //     {
// //         if (sizzleEffect != null)
// //         {
// //             sizzleEffect.SetActive(false);
// //         }
// //         isInteracting = false; // Reset for next interaction
// //         if (audioSource != null) audioSource.clip = null; // Optional: Clear clip
// //     }
// // }



using UnityEngine;

public class BeakerInteraction : MonoBehaviour
{
    public AudioSource audioSource;        // Assign the AudioSource on the beaker
    public AudioClip touchSound;           // Assign the first sound (e.g., clink)
    public AudioClip sizzleSound;          // Assign the second sound (e.g., sizzle)
    public GameObject initialEffect;       // Assign the child initial effect
    public GameObject sizzleEffect;        // Assign the child sizzling effect
    private bool isInteracting = false;

    void Start()
    {
        // Ensure effects are disabled at start
        if (initialEffect != null) initialEffect.SetActive(false);
        if (sizzleEffect != null) sizzleEffect.SetActive(false);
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
        // Play first sound and show initial effect
        if (audioSource != null && touchSound != null)
        {
            audioSource.PlayOneShot(touchSound);
        }
        if (initialEffect != null)
        {
            initialEffect.SetActive(true);
        }

        // Delay the second sound and effect
        Invoke("TriggerSizzle", 4f); // 2-second delay (adjust as needed)
    }

    void TriggerSizzle()
    {
        // Stop initial effect when sizzle starts
        if (initialEffect != null)
        {
            initialEffect.SetActive(false);
        }

        // Play sizzle sound and show sizzle effect
        if (audioSource != null && sizzleSound != null)
        {
            audioSource.PlayOneShot(sizzleSound);
        }
        if (sizzleEffect != null)
        {
            sizzleEffect.SetActive(true);
        }

        // Hide sizzling effect when sound finishes
        if (sizzleSound != null && audioSource != null)
        {
            float soundLength = sizzleSound.length;
            Invoke("ResetEffects", soundLength);
        }
    }

    void ResetEffects()
    {
        if (initialEffect != null)
        {
            initialEffect.SetActive(false);
        }
        if (sizzleEffect != null)
        {
            sizzleEffect.SetActive(false);
        }

        isInteracting = false; // Ready for next interaction
    }
}
