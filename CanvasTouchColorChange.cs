// using UnityEngine;
// using UnityEngine.UI;

// public class CanvasTouchColorChange : MonoBehaviour
// {
//     public Image targetImage;
//     public Color touchedColor = Color.blue;
//     public Color defaultColor = Color.white;

//     void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("RightDropper")) // or "LeftDropper"
//         {
//             targetImage.color = touchedColor;
//         }
//     }

//     void OnTriggerExit(Collider other)
//     {
//         if (other.CompareTag("RightDropper"))
//         {
//             targetImage.color = defaultColor;
//         }
//     }
// }


// using UnityEngine;
// using UnityEngine.UI;

// public class CanvasTouchColorChange : MonoBehaviour
// {
//     public Image targetImage;
//     public Color touchedColor = Color.blue;
//     public Color defaultColor = Color.red;
//     private float radius = 0f;
//     private float maxRadius;

//     void Start()
//     {
//         maxRadius = targetImage.rectTransform.sizeDelta.magnitude / 2f;
//         targetImage.color = defaultColor;
//     }

//     void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("RightDropper"))
//         {
//             StartCoroutine(ChangeColorOverTime());
//         }
//     }

//     void OnTriggerExit(Collider other)
//     {
//         if (other.CompareTag("RightDropper"))
//         {
//             StartCoroutine(ResetColorOverTime());
//         }
//     }

//     System.Collections.IEnumerator ChangeColorOverTime()
//     {
//         while (radius < maxRadius)
//         {
//             radius += Time.deltaTime * maxRadius;
//             UpdateGradientColor();
//             yield return null;
//         }
//         radius = maxRadius;
//         UpdateGradientColor();
//     }

//     System.Collections.IEnumerator ResetColorOverTime()
//     {
//         while (radius > 0f)
//         {
//             radius -= Time.deltaTime * maxRadius;
//             UpdateGradientColor();
//             yield return null;
//         }
//         radius = 0f;
//         targetImage.color = defaultColor;
//     }

//     void UpdateGradientColor()
//     {
//         // Simple linear interpolation for center-outward effect
//         float t = radius / maxRadius;
//         targetImage.color = Color.Lerp(defaultColor, touchedColor, t);
//     }
// }

// using UnityEngine;
// using UnityEngine.UI;

// public class CanvasTouchColorChange : MonoBehaviour
// {
//     public Image targetImage;
//     public Color touchedColor = Color.blue;
//     public Color defaultColor = Color.red;
//     private float radius = 0f;
//     private float maxRadius;
//     public AudioSource audioSource; // Assign your dropping sound AudioSource here
//     public AudioClip dropSound;     // Assign your dropping sound clip here

//     void Start()
//     {
//         maxRadius = targetImage.rectTransform.sizeDelta.magnitude / 2f;
//         targetImage.color = defaultColor;
//     }

//     void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("RightDropper"))
//         {
//             StartCoroutine(ChangeColorOverTime());
//             PlayDropSound();
//         }
//     }

//     void OnTriggerExit(Collider other)
//     {
//         if (other.CompareTag("RightDropper"))
//         {
//             StartCoroutine(ResetColorOverTime());
//         }
//     }

//     System.Collections.IEnumerator ChangeColorOverTime()
//     {
//         while (radius < maxRadius)
//         {
//             radius += Time.deltaTime * maxRadius;
//             UpdateGradientColor();
//             yield return null;
//         }
//         radius = maxRadius;
//         UpdateGradientColor();
//     }

//     System.Collections.IEnumerator ResetColorOverTime()
//     {
//         while (radius > 0f)
//         {
//             radius -= Time.deltaTime * maxRadius * 3f;
//             UpdateGradientColor();
//             yield return null;
//         }
//         radius = 0f;
//         targetImage.color = defaultColor;
//     }

//     void UpdateGradientColor()
//     {
//         float t = radius / maxRadius;
//         targetImage.color = Color.Lerp(defaultColor, touchedColor, t);
//     }

//     void PlayDropSound()
//     {
//         if (audioSource != null && dropSound != null)
//         {
//             audioSource.PlayOneShot(dropSound);
//         }
//     }
// }


// using UnityEngine;
// using UnityEngine.UI;

// public class CanvasTouchColorChange : MonoBehaviour
// {
//     public Image targetImage;
//     public Color touchedColor = Color.blue;
//     public Color defaultColor = Color.red;
//     private float radius = 0f;
//     private float maxRadius;
//     public AudioSource audioSource;      // Assign your dropping sound AudioSource here
//     public AudioClip dropSound;          // Assign your dropping sound clip here
//     public AudioSource colorChangeAudioSource; // Assign a new AudioSource for color change sound
//     public AudioClip colorChangeSound;   // Assign a new audio clip for color change

//     void Start()
//     {
//         maxRadius = targetImage.rectTransform.sizeDelta.magnitude / 2f;
//         targetImage.color = defaultColor;
//     }

//     void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("RightDropper"))
//         {
//             StartCoroutine(ChangeColorOverTime());
//             PlayDropSound();
//         }
//     }

//     void OnTriggerExit(Collider other)
//     {
//         if (other.CompareTag("RightDropper"))
//         {
//             StartCoroutine(ResetColorOverTime());
//         }
//     }

//     System.Collections.IEnumerator ChangeColorOverTime()
//     {
//         PlayColorChangeSound(); // Play sound when color change starts
//         while (radius < maxRadius)
//         {
//             radius += Time.deltaTime * maxRadius;
//             UpdateGradientColor();
//             yield return null;
//         }
//         radius = maxRadius;
//         UpdateGradientColor();
//     }

//     System.Collections.IEnumerator ResetColorOverTime()
//     {
//         while (radius > 0f)
//         {
//             radius -= Time.deltaTime * maxRadius * 3f;
//             UpdateGradientColor();
//             yield return null;
//         }
//         radius = 0f;
//         targetImage.color = defaultColor;
//     }

//     void UpdateGradientColor()
//     {
//         float t = radius / maxRadius;
//         targetImage.color = Color.Lerp(defaultColor, touchedColor, t);
//     }

//     void PlayDropSound()
//     {
//         if (audioSource != null && dropSound != null)
//         {
//             audioSource.PlayOneShot(dropSound);
//         }
//     }

//     void PlayColorChangeSound()
//     {
//         if (colorChangeAudioSource != null && colorChangeSound != null)
//         {
//             colorChangeAudioSource.PlayOneShot(colorChangeSound);
//         }
//     }
// }




using UnityEngine;
using UnityEngine.UI;

public class CanvasTouchColorChange : MonoBehaviour
{
    public Image targetImage;
    public Color touchedColor = Color.blue;
    public Color defaultColor = Color.red;
    private float radius = 0f;
    private float maxRadius;
    public AudioSource audioSource;      // Assign your dropping sound AudioSource here
    public AudioClip dropSound;          // Assign your dropping sound clip for the correct dropper
    public AudioSource colorChangeAudioSource; // Assign a new AudioSource for color change sound
    public AudioClip colorChangeSound;   // Assign a new audio clip for color change
    public AudioClip wrongDropperSound;  // Assign a new audio clip for wrong dropper sound

    void Start()
    {
        maxRadius = targetImage.rectTransform.sizeDelta.magnitude / 2f;
        targetImage.color = defaultColor;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RightDropper"))
        {
            StartCoroutine(ChangeColorOverTime());
            PlayDropSound(); // Play drop sound only for the correct dropper
        }
        else
        {
            PlayWrongDropperSound(); // Play different sound for wrong dropper
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("RightDropper"))
        {
            StartCoroutine(ResetColorOverTime());
        }
    }

    System.Collections.IEnumerator ChangeColorOverTime()
    {
        PlayColorChangeSound(); // Play sound when color change starts
        while (radius < maxRadius)
        {
            radius += Time.deltaTime * maxRadius;
            UpdateGradientColor();
            yield return null;
        }
        radius = maxRadius;
        UpdateGradientColor();
    }

    System.Collections.IEnumerator ResetColorOverTime()
    {
        while (radius > 0f)
        {
            radius -= Time.deltaTime * maxRadius * 3f;
            UpdateGradientColor();
            yield return null;
        }
        radius = 0f;
        targetImage.color = defaultColor;
    }

    void UpdateGradientColor()
    {
        float t = radius / maxRadius;
        targetImage.color = Color.Lerp(defaultColor, touchedColor, t);
    }

    void PlayDropSound()
    {
        if (audioSource != null && dropSound != null)
        {
            audioSource.PlayOneShot(dropSound);
        }
    }

    void PlayColorChangeSound()
    {
        if (colorChangeAudioSource != null && colorChangeSound != null)
        {
            colorChangeAudioSource.PlayOneShot(colorChangeSound);
        }
    }

    void PlayWrongDropperSound()
    {
        if (audioSource != null && wrongDropperSound != null) // Reuse audioSource or assign a new one
        {
            audioSource.PlayOneShot(wrongDropperSound);
        }
    }
}