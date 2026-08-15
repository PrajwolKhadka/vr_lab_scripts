using UnityEngine;

public class OVRHandControllerEnabler : MonoBehaviour
{
    public GameObject leftController;
    public GameObject rightController;

    void Start()
    {
        if (leftController != null) leftController.SetActive(true);
        if (rightController != null) rightController.SetActive(true);
    }
}
