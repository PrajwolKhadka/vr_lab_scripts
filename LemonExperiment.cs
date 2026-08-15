using UnityEngine;
using System.Collections;

public class LemonInkExperiment : MonoBehaviour
{
    [Header("Controller")]
    public GameObject controllerModel;

    [Header("Tools")]
    public GameObject paintBrushInHand;

    [Header("Paper")]
    public GameObject paperOnDesk;
    public GameObject paperInHand;
    public Renderer paperInHandRenderer;
    public Material paperBlankMat;
    public Material paperRevealedMat;

    [Header("UI")]
    public GameObject startButton;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip dipSound;
    public AudioClip writeSound;
    public AudioClip revealSound;

    [Header("Timing")]
    public float brushOffPaperDelay = 3f;
    public float heatRevealDuration = 3f;

    private bool _experimentRunning = false;
    private bool _brushLoaded = false;
    private bool _paperWritten = false;
    private bool _isHeating = false;
    private bool _brushOnPaper = false;
    private bool _messageRevealed = false;
    private Coroutine _brushOffCoroutine;
    private Coroutine _heatCoroutine;

    void Start()
    {
        ResetExperiment();
    }

    public void StartExperiment()
    {
        if (_experimentRunning) return;
        _experimentRunning = true;
        startButton.SetActive(false);
        controllerModel.SetActive(false);
        paintBrushInHand.SetActive(true);
    }

    public void OnDipBrush()
    {
        if (!paintBrushInHand.activeSelf || _brushLoaded) return;
        _brushLoaded = true;
        if (dipSound) audioSource.PlayOneShot(dipSound);
        Debug.Log("Brush loaded with lemon juice");
    }

    public void OnBrushTouchPaper()
    {
        if (!_brushLoaded || _paperWritten) return;
        _brushOnPaper = true;

        if (writeSound && !audioSource.isPlaying)
            audioSource.PlayOneShot(writeSound);

        if (_brushOffCoroutine != null)
            StopCoroutine(_brushOffCoroutine);
    }

    public void OnBrushLeavePaper()
    {
        if (!_brushLoaded || _paperWritten) return;
        _brushOnPaper = false;
        _brushOffCoroutine = StartCoroutine(BrushOffPaperTimer());
    }

    IEnumerator BrushOffPaperTimer()
    {
        yield return new WaitForSeconds(brushOffPaperDelay);

        if (!_brushOnPaper && !_paperWritten)
        {
            _paperWritten = true;
            paintBrushInHand.SetActive(false);
            paperOnDesk.SetActive(false);
            paperInHand.SetActive(true);
            paperInHandRenderer.material = paperBlankMat;
            controllerModel.SetActive(false);
            Debug.Log("Paper taken in hand");
        }
    }

    public void OnPaperTouchCandle()
    {
        if (!_paperWritten || !paperInHand.activeSelf || _isHeating || _messageRevealed) return;
        _heatCoroutine = StartCoroutine(HeatPaperTimer());
    }

    public void OnPaperLeaveCandle()
    {
        if (_messageRevealed) return;
        if (_heatCoroutine != null)
        {
            StopCoroutine(_heatCoroutine);
            _isHeating = false;
        }
    }

    IEnumerator HeatPaperTimer()
    {
        _isHeating = true;
        yield return new WaitForSeconds(heatRevealDuration);

        _messageRevealed = true;
        paperInHandRenderer.material = paperRevealedMat;
        if (revealSound) audioSource.PlayOneShot(revealSound);
        Debug.Log("Message revealed!");

        yield return new WaitForSeconds(5f);
        Debug.Log("Calling ResetExperiment");
        ResetExperiment();
    }

    void ResetExperiment()
    {
        Debug.Log("ResetExperiment called");
        controllerModel.SetActive(true);
        paintBrushInHand.SetActive(false);
        paperOnDesk.SetActive(true);
        paperInHand.SetActive(false);
        startButton.SetActive(true);

        if (paperInHandRenderer != null)
            paperInHandRenderer.material = paperBlankMat;

        _experimentRunning = false;
        _brushLoaded = false;
        _paperWritten = false;
        _isHeating = false;
        _brushOnPaper = false;
        _messageRevealed = false;
        _brushOffCoroutine = null;
        _heatCoroutine = null;
    }

#if UNITY_EDITOR
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A)) StartExperiment();
        if (Input.GetKeyDown(KeyCode.S)) OnDipBrush();
        if (Input.GetKeyDown(KeyCode.D)) OnBrushTouchPaper();
        if (Input.GetKeyDown(KeyCode.F)) OnBrushLeavePaper();
        if (Input.GetKeyDown(KeyCode.G)) OnPaperTouchCandle();
        if (Input.GetKeyDown(KeyCode.H)) OnPaperLeaveCandle();
    }
#endif
}