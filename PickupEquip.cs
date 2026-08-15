using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PickupEquip : MonoBehaviour
{
    [Header("References")]
    public Outline outline;
    public GameObject equippedText;  // Use TextMeshPro (3D), not TextMeshProUGUI

    void Start()
    {
        // Make sure text is hidden at start
        if (equippedText != null)
            equippedText.gameObject.SetActive(false);
    }

    public void OnEquip()
    {
        // Turn off outline
        if (outline != null)
            outline.enabled = false;

        // Show "Equipped" text
        if (equippedText != null)
            equippedText.gameObject.SetActive(true);

        // Stop bobbing
        PickupRotator rotator = GetComponent<PickupRotator>();
        if (rotator != null)
            rotator.enabled = false;
    }
}