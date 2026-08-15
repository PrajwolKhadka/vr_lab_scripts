using UnityEngine;

public class BeakerTrigger : MonoBehaviour
{
    public EvaporationExperiment experimentManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ChinaDish"))
        {
            Debug.Log("China dish touched the beaker.");
            experimentManager.StartEvaporation();
        }
    }
}
