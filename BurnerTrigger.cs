using UnityEngine;

public class BurnerTrigger : MonoBehaviour
{
    public EvaporationExperiment experimentManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Matchstick"))
        {
            Debug.Log("Matchstick touched the burner.");
            experimentManager.ActivateFlame();
        }
    }
}
