using UnityEngine;

public class MicroscopeClickHandler : MonoBehaviour
{
    public CrystallizationExperiment experiment;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PetriDish"))
            experiment.OnClickMicroscope();
    }
}