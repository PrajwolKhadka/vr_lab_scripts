using UnityEngine;
using UnityEngine.UI;

public class TeleportStation : MonoBehaviour
{
    [Header("Destination")]
    public Transform destinationPoint;
    public Transform facingDirection;

    [Header("Label")]
    public string stationName = "Station";

    private TeleportManager _manager;

    void Start()
    {
        _manager = FindObjectOfType<TeleportManager>();
        GetComponent<Button>().onClick.AddListener(OnButtonClicked);

        if (_manager == null)
            Debug.LogError("TeleportManager not found in scene!");
    }

    public void OnButtonClicked()
    {
        Debug.Log("Button clicked on: " + stationName);

        if (_manager == null)
        {
            Debug.LogError("Manager is null!");
            return;
        }

        _manager.TeleportTo(destinationPoint.position, facingDirection.forward);
    }
}