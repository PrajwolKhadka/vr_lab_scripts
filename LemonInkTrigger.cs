using UnityEngine;

public class LemonInkTrigger : MonoBehaviour
{
    public LemonInkExperiment experiment;
    public string triggerType;

    void OnTriggerEnter(Collider other)
    {
        switch (triggerType)
        {
            case "beaker":
                if (other.CompareTag("PaintBrush"))
                    experiment.OnDipBrush();
                break;
            case "paper":
                if (other.CompareTag("PaintBrush"))
                    experiment.OnBrushTouchPaper();
                break;
            case "candle":
                if (other.CompareTag("PaperInHand"))
                    experiment.OnPaperTouchCandle();
                break;
        }
    }

    void OnTriggerExit(Collider other)
    {
        switch (triggerType)
        {
            case "paper":
                if (other.CompareTag("PaintBrush"))
                    experiment.OnBrushLeavePaper();
                break;
            case "candle":
                if (other.CompareTag("PaperInHand"))
                    experiment.OnPaperLeaveCandle();
                break;
        }
    }
}