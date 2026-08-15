using UnityEngine;
using UnityEngine.UI;

public class LitmusTouchHandler : MonoBehaviour
{
    public Image imageToChange;  // Assign your "Image" here in Inspector
    public Color touchedColor = Color.blue;
    public Color defaultColor = Color.white;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RightDropper"))
        {
            imageToChange.color = touchedColor;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("RightDropper"))
        {
            imageToChange.color = defaultColor;
        }
    }
}
