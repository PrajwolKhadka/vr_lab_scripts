using UnityEngine;
using OculusSampleFramework;

public class ControllerTracker : MonoBehaviour
{
    public OVRInput.Controller controller;

    void Update()
    {
        transform.position = OVRInput.GetLocalControllerPosition(controller);
        transform.rotation = OVRInput.GetLocalControllerRotation(controller);
    }
}