using UnityEngine;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    public Button button1; // Reference to Button1
    public Button button2; // Reference to Button2

    void Start()
    {
        // Add listener to Button2's click event
        button2.onClick.AddListener(HideButton1);
    }

    void HideButton1()
    {
        // Hide Button1
        button1.gameObject.SetActive(false);
    }
}