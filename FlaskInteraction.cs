// // // // // // using UnityEngine;
// // // // // // using UnityEngine.UI;
// // // // // // using TMPro;
// // // // // // public class FlaskInteraction : MonoBehaviour
// // // // // // {
// // // // // //     public AudioSource audioSource;        // Assign the AudioSource
// // // // // //     public AudioClip pourSound;            // Assign the pour sound
// // // // // //     public GameObject liquidObject;        // Assign the liquid child object
// // // // // //     public Canvas reactionCanvas;          // Assign the canvas above flask
// // // // // //    public TextMeshProUGUI reactionText;              // Assign the Text component on canvas
// // // // // //     public Color firstMixColor = Color.yellow; // Color after first addition
// // // // // //     public Color finalMixColor = Color.green;  // Color after second addition
// // // // // //     public GameObject neutralizationEffect; // Assign the effect prefab (add later)
// // // // // //     private bool hasBase = false;
// // // // // //     private bool hasAcid = false;

// // // // // //     void Start()
// // // // // //     {
// // // // // //         if (reactionCanvas != null) reactionCanvas.gameObject.SetActive(false);
// // // // // //         if (liquidObject != null) liquidObject.GetComponent<Renderer>().material.color = Color.clear; // Start transparent
// // // // // //     }

// // // // // //     void OnTriggerEnter(Collider other)
// // // // // //     {
// // // // // //         if ((other.CompareTag("LeftTestTube") || other.CompareTag("RightTestTube")) && audioSource != null && pourSound != null)
// // // // // //         {
// // // // // //             audioSource.PlayOneShot(pourSound);
// // // // // //             Debug.Log("Pour sound played at time: " + Time.time);

// // // // // //             // Determine if it's base or acid (example assignment, adjust as needed)
// // // // // //             bool isBase = other.CompareTag("LeftTestTube"); // Left is base (e.g., NaOH)
// // // // // //             bool isAcid = other.CompareTag("RightTestTube"); // Right is acid (e.g., HCl)

// // // // // //             UpdateReaction(isBase, isAcid);
// // // // // //         }
// // // // // //     }

// // // // // //     void UpdateReaction(bool isBase, bool isAcid)
// // // // // //     {
// // // // // //         if (!hasBase && !hasAcid && isBase)
// // // // // //         {
// // // // // //             hasBase = true;
// // // // // //             UpdateCanvas("NaOH");
// // // // // //             UpdateLiquidColor(firstMixColor);
// // // // // //         }
// // // // // //         else if (!hasBase && !hasAcid && isAcid)
// // // // // //         {
// // // // // //             hasAcid = true;
// // // // // //             UpdateCanvas("HCl");
// // // // // //             UpdateLiquidColor(firstMixColor);
// // // // // //         }
// // // // // //         else if (hasBase && !hasAcid && isAcid)
// // // // // //         {
// // // // // //             hasAcid = true;
// // // // // //             UpdateCanvas("NaOH + HCl");
// // // // // //             UpdateLiquidColor(finalMixColor);
// // // // // //             TriggerNeutralization();
// // // // // //         }
// // // // // //         else if (hasAcid && !hasBase && isBase)
// // // // // //         {
// // // // // //             hasBase = true;
// // // // // //             UpdateCanvas("HCl + NaOH");
// // // // // //             UpdateLiquidColor(finalMixColor);
// // // // // //             TriggerNeutralization();
// // // // // //         }
// // // // // //     }

// // // // // //     void UpdateCanvas(string text)
// // // // // //     {
// // // // // //         if (reactionCanvas != null && reactionText != null)
// // // // // //         {
// // // // // //             reactionCanvas.gameObject.SetActive(true);
// // // // // //             reactionText.text = text;
// // // // // //         }
// // // // // //     }

// // // // // //     void UpdateLiquidColor(Color color)
// // // // // //     {
// // // // // //         if (liquidObject != null)
// // // // // //         {
// // // // // //             liquidObject.GetComponent<Renderer>().material.color = color;
// // // // // //         }
// // // // // //     }

// // // // // //     void TriggerNeutralization()
// // // // // //     {
// // // // // //         if (neutralizationEffect != null)
// // // // // //         {
// // // // // //             Instantiate(neutralizationEffect, liquidObject.transform.position, Quaternion.identity);
// // // // // //         }
// // // // // //         // Additional effect logic can be added here later
// // // // // //         StartCoroutine(HideCanvasAfterDelay(3f)); // Hide canvas after 3 seconds
// // // // // //     }

// // // // // //     System.Collections.IEnumerator HideCanvasAfterDelay(float delay)
// // // // // //     {
// // // // // //         yield return new WaitForSeconds(delay);
// // // // // //         if (reactionCanvas != null) reactionCanvas.gameObject.SetActive(false);
// // // // // //     }
// // // // // // }


// // // // // using UnityEngine;
// // // // // using UnityEngine.UI;
// // // // // using TMPro;

// // // // // public class FlaskInteraction : MonoBehaviour
// // // // // {
// // // // //     public AudioSource audioSource;        // Assign the AudioSource
// // // // //     public AudioClip pourSound;            // Assign the pour sound
// // // // //     public GameObject liquidObject;        // Assign the liquid child object
// // // // //     public Canvas reactionCanvas;          // Assign the canvas above flask
// // // // //     public TextMeshProUGUI reactionText;   // Assign the Text component on canvas
// // // // //     public Color firstMixColor = Color.yellow; // Color after first addition
// // // // //     public Color finalMixColor = Color.green;  // Color after second addition
// // // // //     public GameObject neutralizationEffect; // Assign the effect prefab (add later)

// // // // //     private bool hasBase = false;
// // // // //     private bool hasAcid = false;

// // // // //     private string baseName = "";
// // // // //     private string acidName = "";

// // // // //     void Start()
// // // // //     {
// // // // //         if (reactionCanvas != null) reactionCanvas.gameObject.SetActive(false);
// // // // //         if (liquidObject != null) liquidObject.GetComponent<Renderer>().material.color = Color.clear; // Start transparent
// // // // //     }

// // // // //     void OnTriggerEnter(Collider other)
// // // // //     {
// // // // //         if ((other.CompareTag("LeftTestTube") || other.CompareTag("RightTestTube")) && audioSource != null && pourSound != null)
// // // // //         {
// // // // //             audioSource.PlayOneShot(pourSound);
// // // // //             Debug.Log("Pour sound played at time: " + Time.time);

// // // // //             bool isBase = other.CompareTag("LeftTestTube"); // Left is base (example)
// // // // //             bool isAcid = other.CompareTag("RightTestTube"); // Right is acid (example)

// // // // //             HandleReaction(isBase, isAcid);
// // // // //         }
// // // // //     }

// // // // //     void HandleReaction(bool isBase, bool isAcid)
// // // // //     {
// // // // //         if (isBase && !hasBase)
// // // // //         {
// // // // //             hasBase = true;
// // // // //             baseName = "NaOH"; // You can customize to get this dynamically
// // // // //             UpdateCanvas(baseName);
// // // // //             UpdateLiquidColor(firstMixColor);
// // // // //         }
// // // // //         else if (isAcid && !hasAcid)
// // // // //         {
// // // // //             hasAcid = true;
// // // // //             acidName = "HCl"; // You can customize to get this dynamically
// // // // //             UpdateCanvas(acidName);
// // // // //             UpdateLiquidColor(firstMixColor);
// // // // //         }

// // // // //         if (hasBase && hasAcid)
// // // // //         {
// // // // //             // Show combined names first
// // // // //             UpdateCanvas(baseName + " + " + acidName);

// // // // //             // Change liquid color to final mix color
// // // // //             UpdateLiquidColor(finalMixColor);

// // // // //             // Play neutralization effect
// // // // //             TriggerNeutralization();
// // // // //         }
// // // // //     }

// // // // //     void UpdateCanvas(string text)
// // // // //     {
// // // // //         if (reactionCanvas != null && reactionText != null)
// // // // //         {
// // // // //             reactionCanvas.gameObject.SetActive(true);
// // // // //             reactionText.text = text;
// // // // //         }
// // // // //     }

// // // // //     void UpdateLiquidColor(Color color)
// // // // //     {
// // // // //         if (liquidObject != null)
// // // // //         {
// // // // //             liquidObject.GetComponent<Renderer>().material.color = color;
// // // // //         }
// // // // //     }

// // // // //     void TriggerNeutralization()
// // // // //     {
// // // // //         if (neutralizationEffect != null)
// // // // //         {
// // // // //             Instantiate(neutralizationEffect, liquidObject.transform.position, Quaternion.identity);
// // // // //         }

// // // // //         // After 2 seconds, show final product text
// // // // //         StartCoroutine(ShowFinalProduct(2f));
// // // // //     }

// // // // //     System.Collections.IEnumerator ShowFinalProduct(float delay)
// // // // //     {
// // // // //         yield return new WaitForSeconds(delay);

// // // // //         if (reactionText != null)
// // // // //         {
// // // // //             reactionText.text = $"{baseName} + {acidName} = H₂O + NaCl";
// // // // //         }

// // // // //         // Optionally hide canvas after some time
// // // // //         StartCoroutine(HideCanvasAfterDelay(3f));
// // // // //     }

// // // // //     System.Collections.IEnumerator HideCanvasAfterDelay(float delay)
// // // // //     {
// // // // //         yield return new WaitForSeconds(delay);

// // // // //         if (reactionCanvas != null)
// // // // //             reactionCanvas.gameObject.SetActive(false);
// // // // //     }
// // // // // }


// // // // using UnityEngine;
// // // // using UnityEngine.UI;
// // // // using TMPro;

// // // // public class FlaskInteraction : MonoBehaviour
// // // // {
// // // //     public AudioSource audioSource;            // Assign the AudioSource
// // // //     public AudioClip pourSound;                // Assign the pour sound
// // // //     public GameObject liquidObject;            // Assign the liquid child object
// // // //     public Canvas reactionCanvas;              // Assign the canvas above flask
// // // //     public TextMeshProUGUI reactionText;       // Assign the Text component on canvas
// // // //     public Color firstMixColor = Color.yellow; // Color after first addition
// // // //     public Color finalMixColor = Color.green;  // Color after second addition
// // // //     public GameObject neutralizationEffect;    // Assign the effect prefab

// // // //     private bool hasBase = false;
// // // //     private bool hasAcid = false;

// // // //     private string baseName = "";
// // // //     private string acidName = "";

// // // //     private Renderer liquidRenderer;

// // // //     void Start()
// // // //     {
// // // //         if (reactionCanvas != null)
// // // //             reactionCanvas.gameObject.SetActive(false);

// // // //         if (liquidObject != null)
// // // //         {
// // // //             liquidRenderer = liquidObject.GetComponent<Renderer>();
// // // //             liquidRenderer.material.color = Color.clear; // Start transparent
// // // //         }
// // // //     }

// // // //     void OnTriggerEnter(Collider other)
// // // //     {
// // // //         if ((other.CompareTag("LeftTestTube") || other.CompareTag("RightTestTube")) && audioSource != null && pourSound != null)
// // // //         {
// // // //             audioSource.PlayOneShot(pourSound);
// // // //             Debug.Log("Pour sound played at time: " + Time.time);

// // // //             bool isBase = other.CompareTag("LeftTestTube");
// // // //             bool isAcid = other.CompareTag("RightTestTube");

// // // //             HandleReaction(isBase, isAcid);
// // // //         }
// // // //     }

// // // //     void HandleReaction(bool isBase, bool isAcid)
// // // //     {
// // // //         if (isBase && !hasBase)
// // // //         {
// // // //             hasBase = true;
// // // //             baseName = "NaOH"; // You can customize this later
// // // //             UpdateCanvas(baseName);
// // // //             ChangeLiquidColor(firstMixColor);
// // // //         }
// // // //         else if (isAcid && !hasAcid)
// // // //         {
// // // //             hasAcid = true;
// // // //             acidName = "HCl"; // You can customize this later
// // // //             UpdateCanvas(acidName);
// // // //             ChangeLiquidColor(firstMixColor);
// // // //         }

// // // //         // When both are present
// // // //         if (hasBase && hasAcid)
// // // //         {
// // // //             UpdateCanvas(baseName + " + " + acidName);
// // // //             ChangeLiquidColor(finalMixColor);
// // // //             TriggerNeutralization();
// // // //         }
// // // //     }

// // // //     void UpdateCanvas(string text)
// // // //     {
// // // //         if (reactionCanvas != null && reactionText != null)
// // // //         {
// // // //             reactionCanvas.gameObject.SetActive(true);
// // // //             reactionText.text = text;
// // // //         }
// // // //     }

// // // //     void ChangeLiquidColor(Color targetColor)
// // // //     {
// // // //         if (liquidRenderer != null)
// // // //             StartCoroutine(SmoothColorChange(targetColor));
// // // //     }

// // // //     System.Collections.IEnumerator SmoothColorChange(Color targetColor)
// // // //     {
// // // //         Color startColor = liquidRenderer.material.color;
// // // //         float duration = 1f;
// // // //         float time = 0f;

// // // //         while (time < duration)
// // // //         {
// // // //             liquidRenderer.material.color = Color.Lerp(startColor, targetColor, time / duration);
// // // //             time += Time.deltaTime;
// // // //             yield return null;
// // // //         }

// // // //         liquidRenderer.material.color = targetColor;
// // // //     }

// // // //     void TriggerNeutralization()
// // // //     {
// // // //         if (neutralizationEffect != null)
// // // //         {
// // // //             Instantiate(neutralizationEffect, liquidObject.transform.position, Quaternion.identity);
// // // //         }

// // // //         StartCoroutine(ShowFinalProduct(2f)); // Wait before showing final product
// // // //     }

// // // //     System.Collections.IEnumerator ShowFinalProduct(float delay)
// // // //     {
// // // //         yield return new WaitForSeconds(delay);

// // // //         if (reactionText != null)
// // // //         {
// // // //             reactionText.text = $"{baseName} + {acidName} = H₂O + NaCl";
// // // //         }

// // // //         StartCoroutine(HideCanvasAfterDelay(3f)); // Optionally hide after showing final product
// // // //     }

// // // //     System.Collections.IEnumerator HideCanvasAfterDelay(float delay)
// // // //     {
// // // //         yield return new WaitForSeconds(delay);

// // // //         if (reactionCanvas != null)
// // // //             reactionCanvas.gameObject.SetActive(false);
// // // //     }
// // // // }



// // // using UnityEngine;
// // // using UnityEngine.UI;
// // // using TMPro;

// // // public class FlaskInteraction : MonoBehaviour
// // // {
// // //     public AudioSource audioSource;            // Assign the AudioSource
// // //     public AudioClip pourSound;                // Assign the pour sound
// // //     public GameObject liquidObject;            // Assign the liquid child object
// // //     public Canvas reactionCanvas;              // Assign the canvas above flask
// // //     public TextMeshProUGUI reactionText;       // Assign the Text component on canvas
// // //     public Color firstMixColor = Color.yellow; // Color after first addition
// // //     public Color finalMixColor = Color.green;  // Color after second addition
// // //     public GameObject neutralizationEffect;    // Effect already in hierarchy (drag here)

// // //     private bool hasBase = false;
// // //     private bool hasAcid = false;

// // //     private string baseName = "";
// // //     private string acidName = "";

// // //     private Renderer liquidRenderer;

// // //     void Start()
// // //     {
// // //         if (reactionCanvas != null)
// // //             reactionCanvas.gameObject.SetActive(false);

// // //         if (neutralizationEffect != null)
// // //             neutralizationEffect.SetActive(false); // Disable the effect at start

// // //         if (liquidObject != null)
// // //         {
// // //             liquidRenderer = liquidObject.GetComponent<Renderer>();
// // //             liquidRenderer.material.color = Color.clear; // Start transparent
// // //         }
// // //     }

// // //     void OnTriggerEnter(Collider other)
// // //     {
// // //         if ((other.CompareTag("LeftTestTube") || other.CompareTag("RightTestTube")) && audioSource != null && pourSound != null)
// // //         {
// // //             audioSource.PlayOneShot(pourSound);
// // //             Debug.Log("Pour sound played at time: " + Time.time);

// // //             bool isBase = other.CompareTag("LeftTestTube");
// // //             bool isAcid = other.CompareTag("RightTestTube");

// // //             HandleReaction(isBase, isAcid);
// // //         }
// // //     }

// // //     void HandleReaction(bool isBase, bool isAcid)
// // //     {
// // //         if (isBase && !hasBase)
// // //         {
// // //             hasBase = true;
// // //             baseName = "NaOH (Base)";
// // //             UpdateCanvas(baseName);
// // //             ChangeLiquidColor(firstMixColor);
// // //         }
// // //         else if (isAcid && !hasAcid)
// // //         {
// // //             hasAcid = true;
// // //             acidName = "HCl (Acid)";
// // //             UpdateCanvas(acidName);
// // //             ChangeLiquidColor(firstMixColor);
// // //         }

// // //         if (hasBase && hasAcid)
// // //         {
// // //             UpdateCanvas(baseName + " + " + acidName);
// // //             ChangeLiquidColor(finalMixColor);
// // //             TriggerNeutralization();
// // //         }
// // //     }

// // //     void UpdateCanvas(string text)
// // //     {
// // //         if (reactionCanvas != null && reactionText != null)
// // //         {
// // //             reactionCanvas.gameObject.SetActive(true);
// // //             reactionText.text = text;
// // //         }
// // //     }

// // //     void ChangeLiquidColor(Color targetColor)
// // //     {
// // //         if (liquidRenderer != null)
// // //             StartCoroutine(SmoothColorChange(targetColor));
// // //     }

// // //     System.Collections.IEnumerator SmoothColorChange(Color targetColor)
// // //     {
// // //         Color startColor = liquidRenderer.material.color;
// // //         float duration = 1f;
// // //         float time = 0f;

// // //         while (time < duration)
// // //         {
// // //             liquidRenderer.material.color = Color.Lerp(startColor, targetColor, time / duration);
// // //             time += Time.deltaTime;
// // //             yield return null;
// // //         }

// // //         liquidRenderer.material.color = targetColor;
// // //     }

// // //     void TriggerNeutralization()
// // //     {
// // //         if (neutralizationEffect != null)
// // //         {
// // //             neutralizationEffect.SetActive(true);
// // //             Invoke(nameof(StopEffect), 3f); // Stop effect after 3 seconds
// // //         }

// // //         StartCoroutine(ShowFinalProduct(2f));
// // //     }

// // //     void StopEffect()
// // //     {
// // //         if (neutralizationEffect != null)
// // //             neutralizationEffect.SetActive(false);
// // //     }

// // //     System.Collections.IEnumerator ShowFinalProduct(float delay)
// // //     {
// // //         yield return new WaitForSeconds(delay);

// // //         if (reactionText != null)
// // //             reactionText.text = $"{baseName} + {acidName} = H2O(Water) + NaCl(Table Salt)";

// // //         yield return new WaitForSeconds(6f);
// // //         ResetReaction();
// // //     }

// // //     public void ResetReaction()
// // //     {
// // //         StopAllCoroutines();

// // //         hasBase = false;
// // //         hasAcid = false;
// // //         baseName = "";
// // //         acidName = "";

// // //         if (liquidRenderer != null)
// // //             liquidRenderer.material.color = Color.clear;

// // //         if (reactionCanvas != null)
// // //             reactionCanvas.gameObject.SetActive(false);

// // //         if (neutralizationEffect != null)
// // //             neutralizationEffect.SetActive(false);

// // //         Debug.Log("Reaction reset.");
// // //     }
// // // }


// // using UnityEngine;
// // using UnityEngine.UI;
// // using TMPro;

// // public class FlaskInteraction : MonoBehaviour
// // {
// //     public AudioSource audioSource;            // Assign the AudioSource
// //     public AudioClip pourSound;                // Sound when any liquid is poured
// //     public AudioClip finalReactionSound;       // Sound when final color appears

// //     public GameObject liquidObject;            // Liquid child object
// //     public Canvas reactionCanvas;              // Canvas above flask
// //     public TextMeshProUGUI reactionText;       // Text component on canvas

// //     public Color firstMixColor = Color.yellow; // Color after first addition
// //     public Color finalMixColor = Color.green;  // Color after second addition

// //     public GameObject neutralizationEffect;    // Effect prefab in scene (drag it here)

// //     private bool hasBase = false;
// //     private bool hasAcid = false;

// //     private string baseName = "";
// //     private string acidName = "";

// //     private Renderer liquidRenderer;

// //     void Start()
// //     {
// //         if (reactionCanvas != null)
// //             reactionCanvas.gameObject.SetActive(false);

// //         if (neutralizationEffect != null)
// //             neutralizationEffect.SetActive(false); // Effect should be inactive at start

// //         if (liquidObject != null)
// //         {
// //             liquidRenderer = liquidObject.GetComponent<Renderer>();
// //             liquidRenderer.material.color = Color.clear; // Start with transparent liquid
// //         }
// //     }

// //     void OnTriggerEnter(Collider other)
// //     {
// //         if ((other.CompareTag("LeftTestTube") || other.CompareTag("RightTestTube")) && audioSource != null && pourSound != null)
// //         {
// //             audioSource.PlayOneShot(pourSound);
// //             Debug.Log("Pour sound played at time: " + Time.time);

// //             bool isBase = other.CompareTag("LeftTestTube");
// //             bool isAcid = other.CompareTag("RightTestTube");

// //             HandleReaction(isBase, isAcid);
// //         }
// //     }

// //     void HandleReaction(bool isBase, bool isAcid)
// //     {
// //         if (isBase && !hasBase)
// //         {
// //             hasBase = true;
// //             baseName = "NaOH"; // Customize as needed
// //             UpdateCanvas(baseName);
// //             ChangeLiquidColor(firstMixColor);
// //         }
// //         else if (isAcid && !hasAcid)
// //         {
// //             hasAcid = true;
// //             acidName = "HCl"; // Customize as needed
// //             UpdateCanvas(acidName);
// //             ChangeLiquidColor(firstMixColor);
// //         }

// //         if (hasBase && hasAcid)
// //         {
// //             UpdateCanvas(baseName + " + " + acidName);
// //             ChangeLiquidColor(finalMixColor);

// //             // 🔊 Play final reaction sound
// //             if (finalReactionSound != null && audioSource != null)
// //             {
// //                 audioSource.PlayOneShot(finalReactionSound);
// //             }

// //             TriggerNeutralization();
// //         }
// //     }

// //     void UpdateCanvas(string text)
// //     {
// //         if (reactionCanvas != null && reactionText != null)
// //         {
// //             reactionCanvas.gameObject.SetActive(true);
// //             reactionText.text = text;
// //         }
// //     }

// //     void ChangeLiquidColor(Color targetColor)
// //     {
// //         if (liquidRenderer != null)
// //             StartCoroutine(SmoothColorChange(targetColor));
// //     }

// //     System.Collections.IEnumerator SmoothColorChange(Color targetColor)
// //     {
// //         Color startColor = liquidRenderer.material.color;
// //         float duration = 1f;
// //         float time = 0f;

// //         while (time < duration)
// //         {
// //             liquidRenderer.material.color = Color.Lerp(startColor, targetColor, time / duration);
// //             time += Time.deltaTime;
// //             yield return null;
// //         }

// //         liquidRenderer.material.color = targetColor;
// //     }

// //     void TriggerNeutralization()
// //     {
// //         if (neutralizationEffect != null)
// //         {
// //             neutralizationEffect.SetActive(true);
// //             Invoke(nameof(StopEffect), 3f); // Stop effect after 3 seconds
// //         }

// //         StartCoroutine(ShowFinalProduct(2f)); // Show final product after delay
// //     }

// //     void StopEffect()
// //     {
// //         if (neutralizationEffect != null)
// //             neutralizationEffect.SetActive(false);
// //     }

// //     System.Collections.IEnumerator ShowFinalProduct(float delay)
// //     {
// //         yield return new WaitForSeconds(delay);

// //         if (reactionText != null)
// //             reactionText.text = $"{baseName} + {acidName} = H₂O + NaCl";

// //         // Optional auto-reset after 3 seconds
// //         yield return new WaitForSeconds(3f);
// //         ResetReaction();
// //     }

// //     public void ResetReaction()
// //     {
// //         StopAllCoroutines();

// //         hasBase = false;
// //         hasAcid = false;
// //         baseName = "";
// //         acidName = "";

// //         if (liquidRenderer != null)
// //             liquidRenderer.material.color = Color.clear;

// //         if (reactionCanvas != null)
// //             reactionCanvas.gameObject.SetActive(false);

// //         if (neutralizationEffect != null)
// //             neutralizationEffect.SetActive(false);

// //         Debug.Log("Reaction reset.");
// //     }

// //     // Optional: Reset when player leaves flask
// //     void OnTriggerExit(Collider other)
// //     {
// //         if (other.CompareTag("LeftTestTube") || other.CompareTag("RightTestTube"))
// //         {
// //             ResetReaction();
// //         }
// //     }
// // }


// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;

// public class FlaskInteraction : MonoBehaviour
// {
//     public AudioSource audioSource;            // Assign the AudioSource
//     public AudioClip pourSound;                // Sound when any liquid is poured
//     public AudioClip finalReactionSound;       // Sound when final color appears

//     public GameObject liquidObject;            // Liquid child object
//     public Canvas reactionCanvas;              // Canvas above flask
//     public TextMeshProUGUI reactionText;       // Text component on canvas

//     public Color baseColor = Color.blue;       // Color when base is added first
//     public Color acidColor = Color.red;        // Color when acid is added first
//     public Color finalMixColor = new Color(0.5f, 0f, 0.5f); // Purple final color

//     public GameObject neutralizationEffect;    // Effect prefab in scene (drag here)

//     private bool hasBase = false;
//     private bool hasAcid = false;

//     private string baseName = "";
//     private string acidName = "";

//     private Renderer liquidRenderer;

//     void Start()
//     {
//         if (reactionCanvas != null)
//             reactionCanvas.gameObject.SetActive(false);

//         if (neutralizationEffect != null)
//             neutralizationEffect.SetActive(false); // Effect should be inactive at start

//         if (liquidObject != null)
//         {
//             liquidRenderer = liquidObject.GetComponent<Renderer>();
//             liquidRenderer.material.color = Color.clear; // Start with transparent liquid
//         }
//     }

//     void OnTriggerEnter(Collider other)
//     {
//         if ((other.CompareTag("LeftTestTube") || other.CompareTag("RightTestTube")) && audioSource != null && pourSound != null)
//         {
//             audioSource.PlayOneShot(pourSound);
//             Debug.Log("Pour sound played at time: " + Time.time);

//             bool isBase = other.CompareTag("LeftTestTube");
//             bool isAcid = other.CompareTag("RightTestTube");

//             HandleReaction(isBase, isAcid);
//         }
//     }

//     void HandleReaction(bool isBase, bool isAcid)
//     {
//         if (isBase && !hasBase && !hasAcid)
//         {
//             hasBase = true;
//             baseName = "NaOH(Sodium Hydroxide)";
//             UpdateCanvas(baseName);
//             ChangeLiquidColor(baseColor);
//         }
//         else if (isAcid && !hasAcid && !hasBase)
//         {
//             hasAcid = true;
//             acidName = "HCl(Hydrochloric Acid)";
//             UpdateCanvas(acidName);
//             ChangeLiquidColor(acidColor);
//         }
//         else if (isBase && !hasBase && hasAcid)
//         {
//             hasBase = true;
//             baseName = "NaOH(Sodium Hydroxide)";
//             UpdateCanvas(acidName + " + " + baseName);
//             ChangeLiquidColor(finalMixColor);
//             PlayFinalReactionSound();
//             TriggerNeutralization();
//         }
//         else if (isAcid && !hasAcid && hasBase)
//         {
//             hasAcid = true;
//             acidName = "HCl(Hydrochloric Acid)";
//             UpdateCanvas(baseName + " + " + acidName);
//             ChangeLiquidColor(finalMixColor);
//             PlayFinalReactionSound();
//             TriggerNeutralization();
//         }
//     }

//     void PlayFinalReactionSound()
//     {
//         if (finalReactionSound != null && audioSource != null)
//         {
//             audioSource.PlayOneShot(finalReactionSound);
//         }
//     }

//     void UpdateCanvas(string text)
//     {
//         if (reactionCanvas != null && reactionText != null)
//         {
//             reactionCanvas.gameObject.SetActive(true);
//             reactionText.text = text;
//         }
//     }

//     void ChangeLiquidColor(Color targetColor)
//     {
//         if (liquidRenderer != null)
//             StartCoroutine(SmoothColorChange(targetColor));
//     }

//     System.Collections.IEnumerator SmoothColorChange(Color targetColor)
//     {
//         Color startColor = liquidRenderer.material.color;
//         float duration = 1f;
//         float time = 0f;

//         while (time < duration)
//         {
//             liquidRenderer.material.color = Color.Lerp(startColor, targetColor, time / duration);
//             time += Time.deltaTime;
//             yield return null;
//         }

//         liquidRenderer.material.color = targetColor;
//     }

//     void TriggerNeutralization()
//     {
//         if (neutralizationEffect != null)
//         {
//             neutralizationEffect.SetActive(true);
//             Invoke(nameof(StopEffect), 5f); // Stop effect after 3 seconds
//         }

//         StartCoroutine(ShowFinalProduct(3f));
//     }

//     void StopEffect()
//     {
//         if (neutralizationEffect != null)
//             neutralizationEffect.SetActive(false);
//     }

//     System.Collections.IEnumerator ShowFinalProduct(float delay)
//     {
//         yield return new WaitForSeconds(delay);

//         if (reactionText != null)
//             reactionText.text = $"{baseName} + {acidName} = H<sub>2</sub>O(Water) + NaCl(Sodium Chloride)";

//         // Auto reset after 3 seconds
//         yield return new WaitForSeconds(6f);
//         ResetReaction();
//     }

//     public void ResetReaction()
//     {
//         StopAllCoroutines();

//         hasBase = false;
//         hasAcid = false;
//         baseName = "";
//         acidName = "";

//         if (liquidRenderer != null)
//             liquidRenderer.material.color = Color.clear;

//         if (reactionCanvas != null)
//             reactionCanvas.gameObject.SetActive(false);

//         if (neutralizationEffect != null)
//             neutralizationEffect.SetActive(false);

//         Debug.Log("Reaction reset.");
//     }

//     // (Removed OnTriggerExit - NO AUTO RESET ON EXIT)
// }


using UnityEngine;
using TMPro;

public class FlaskAdvancedReaction : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip pourSound;
    public AudioClip finalReactionSound;

    public GameObject liquidObject;
    public GameObject neutralizationEffect;

    public Canvas firstChemicalCanvas;
    public Canvas secondChemicalCanvas;
    public Canvas finalResultCanvas;

    public TextMeshProUGUI firstChemicalText;
    public TextMeshProUGUI secondChemicalText;
    public TextMeshProUGUI finalResultText;

    public Color baseColor = Color.blue;
    public Color acidColor = Color.red;
    public Color finalMixColor = new Color(0.5f, 0f, 0.5f); // Purple

    private bool hasBase = false;
    private bool hasAcid = false;

    private string baseName = "";
    private string acidName = "";

    private Renderer liquidRenderer;

    void Start()
    {
        // Disable all canvases at the start
        firstChemicalCanvas.gameObject.SetActive(false);
        secondChemicalCanvas.gameObject.SetActive(false);
        finalResultCanvas.gameObject.SetActive(false);

        if (neutralizationEffect != null)
            neutralizationEffect.SetActive(false);

        if (liquidObject != null)
        {
            liquidRenderer = liquidObject.GetComponent<Renderer>();
            liquidRenderer.material.color = Color.clear;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if ((other.CompareTag("LeftTestTube") || other.CompareTag("RightTestTube")) && audioSource != null && pourSound != null)
        {
            audioSource.PlayOneShot(pourSound);
            Debug.Log("Pour sound played at time: " + Time.time);

            bool isBase = other.CompareTag("LeftTestTube");
            bool isAcid = other.CompareTag("RightTestTube");

            HandleReaction(isBase, isAcid);
        }
    }

    void HandleReaction(bool isBase, bool isAcid)
    {
        if (isBase && !hasBase && !hasAcid)
        {
            hasBase = true;
            baseName = "NaOH(Sodium Hydroxide)";
            ShowFirstCanvas(baseName);
            ChangeLiquidColor(baseColor);
        }
        else if (isAcid && !hasAcid && !hasBase)
        {
            hasAcid = true;
            acidName = "HCl(Hydrochloric Acid)";
            ShowFirstCanvas(acidName);
            ChangeLiquidColor(acidColor);
        }
        else if (isBase && !hasBase && hasAcid)
        {
            hasBase = true;
            baseName = "NaOH(Sodium Hydroxide)";
            ShowSecondCanvas(baseName);
            ChangeLiquidColor(finalMixColor);
            PlayFinalReactionSound();
            TriggerReactionSequence();
        }
        else if (isAcid && !hasAcid && hasBase)
        {
            hasAcid = true;
            acidName = "HCl(Hydrochloric Acid)";
            ShowSecondCanvas(acidName);
            ChangeLiquidColor(finalMixColor);
            PlayFinalReactionSound();
            TriggerReactionSequence();
        }
    }

    void ShowFirstCanvas(string chemicalName)
    {
        firstChemicalCanvas.gameObject.SetActive(true);
        if (firstChemicalText != null)
            firstChemicalText.text = chemicalName;
    }

    void ShowSecondCanvas(string chemicalName)
    {
        secondChemicalCanvas.gameObject.SetActive(true);
        if (secondChemicalText != null)
            secondChemicalText.text = chemicalName;
    }

    void ChangeLiquidColor(Color color)
    {
        if (liquidRenderer != null)
            liquidRenderer.material.color = color;
    }

    void PlayFinalReactionSound()
    {
        if (finalReactionSound != null && audioSource != null)
            audioSource.PlayOneShot(finalReactionSound);
    }

    void TriggerReactionSequence()
    {
        if (neutralizationEffect != null)
            neutralizationEffect.SetActive(true);

        StartCoroutine(ReactionDisplaySequence());
    }

    System.Collections.IEnumerator ReactionDisplaySequence()
    {
        // Wait 2 seconds to simulate reaction start
        yield return new WaitForSeconds(4f);

        // Hide first two canvases
        firstChemicalCanvas.gameObject.SetActive(false);
        secondChemicalCanvas.gameObject.SetActive(false);

        // Show final reaction result
        finalResultCanvas.gameObject.SetActive(true);
        if (finalResultText != null)
            finalResultText.text = "H<sub>2</sub>O(Water) + NaCl(Sodium Chloride)";

        // Optional: Stop effect after 3 seconds
        yield return new WaitForSeconds(3f);
        if (neutralizationEffect != null)
            neutralizationEffect.SetActive(false);

        // Optional: Auto-reset after showing final result
        yield return new WaitForSeconds(8f);
        ResetReaction();
    }

    public void ResetReaction()
    {
        hasBase = false;
        hasAcid = false;
        baseName = "";
        acidName = "";

        if (liquidRenderer != null)
            liquidRenderer.material.color = Color.clear;

        firstChemicalCanvas.gameObject.SetActive(false);
        secondChemicalCanvas.gameObject.SetActive(false);
        finalResultCanvas.gameObject.SetActive(false);

        if (neutralizationEffect != null)
            neutralizationEffect.SetActive(false);

        Debug.Log("Reaction reset.");
    }
}
