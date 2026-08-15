using UnityEngine;

public class CrystallizationTrigger : MonoBehaviour
{
    public CrystallizationExperiment experiment;
    public string triggerType;

    void OnTriggerEnter(Collider other)
    {
        switch (triggerType)
        {
            case "pourkno3":
                if (other.CompareTag("KNO3InHand"))
                    experiment.OnPourKNO3();
                break;
            case "pourwater":
                if (other.CompareTag("WaterInHand"))
                    experiment.OnPourWater();
                break;
        }
    }
}