using UnityEngine;

public class PickupRotator : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 90f;
    public Vector3 rotationAxis = Vector3.up; 

    [Header("Hover Bob Settings")]
    public bool enableHoverBob = true;
    public float bobHeight = 0.15f; 
    public float bobSpeed = 1.5f;    

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // Continuous rotation
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime, Space.World);

        // Optional hover bob up and down
        if (enableHoverBob)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        }
    }
}