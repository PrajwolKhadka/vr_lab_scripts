// using UnityEngine;

// public class TeleportManager : MonoBehaviour
// {
//     public Transform cameraRig;
//     public Transform centerEyeAnchor;

//     public void TeleportTo(Vector3 destination, Vector3 facingDir)
//     {
//         Debug.Log($"TeleportTo called | destination: {destination} | cameraRig: {cameraRig.position} | centerEye: {centerEyeAnchor.position}");
    
//         Vector3 headOffset = centerEyeAnchor.position - cameraRig.position;
//         headOffset.y = 0;
//         cameraRig.position = destination - headOffset;

//         float targetYaw = Quaternion.LookRotation(facingDir).eulerAngles.y;
//         float currentYaw = centerEyeAnchor.eulerAngles.y;
//         cameraRig.Rotate(0, targetYaw - currentYaw, 0);
//     }
// }

using UnityEngine;

public class TeleportManager : MonoBehaviour
{
    public Transform cameraRig;
    public Transform centerEyeAnchor;

    public void TeleportTo(Vector3 destination, Vector3 facingDir)
    {
        // Fix rotation FIRST
        float targetYaw = Quaternion.LookRotation(facingDir).eulerAngles.y;
        float currentYaw = centerEyeAnchor.eulerAngles.y;
        cameraRig.Rotate(0, targetYaw - currentYaw, 0);

        // Then fix position AFTER rotation is applied
        Vector3 headOffset = centerEyeAnchor.position - cameraRig.position;
        headOffset.y = 0;
        cameraRig.position = destination - headOffset;
    }
}