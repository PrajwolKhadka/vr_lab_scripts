using UnityEngine;

public class HydrogenBalloonTrigger : MonoBehaviour
{
    public HydrogenBalloonExperiment experiment;
    public string triggerType; // "placeballoon" or "ignite"

    void OnTriggerEnter(Collider other)
    {
        switch (triggerType)
        {
            case "placeballoon":
                if (other.CompareTag("BalloonInHand"))
                    experiment.OnPlaceBalloon();
                break;
            case "ignite":
                if (other.CompareTag("FlameThrower"))
                    experiment.OnFlameTouchBalloon();
                break;
        }
    }
}