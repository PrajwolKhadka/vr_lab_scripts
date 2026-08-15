using UnityEngine;

public class ExperimentManager : MonoBehaviour
{
    [Header("Hand Models")]
    public GameObject controllerModel;
    public GameObject chinaDishModel;

    [Header("This Experiment")]
    public GameObject startButton;           // Button next to this beaker
    public GameObject beakerRoot;            // Root of this beaker + effects

    private bool isExperimentRunning = false;

    void Start()
    {
        ResetToInitialState();
    }

    // Called when player clicks the Start Button near the beaker
    public void OnStartButtonClicked()
    {
        if (isExperimentRunning) return;

        isExperimentRunning = true;

        // Switch hand model: Controller → China Dish
        if (controllerModel != null) controllerModel.SetActive(false);
        if (chinaDishModel != null) chinaDishModel.SetActive(true);

        // Hide start button during experiment
        if (startButton != null) startButton.SetActive(false);

        Debug.Log("Experiment Started - China Dish Activated");
    }

    // Call this from BeakerInteraction when the reaction is fully finished
    public void EndCurrentExperiment()
    {
        if (!isExperimentRunning) return;

        // Hide China Dish
        if (chinaDishModel != null)
            chinaDishModel.SetActive(false);

        // Wait 3 seconds then reset
        Invoke("ResetToInitialState", 3f);
    }

    private void ResetToInitialState()
    {
        // Show controller again
        if (controllerModel != null) controllerModel.SetActive(true);
        if (chinaDishModel != null) chinaDishModel.SetActive(false);

        // Show start button again
        if (startButton != null) startButton.SetActive(true);

        isExperimentRunning = false;

        Debug.Log("Experiment Reset - Ready for next try");
    }
}