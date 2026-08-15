using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class TutorialCanvasManager : MonoBehaviour
{
    [Header("References")]
    public GameObject     tutorialCanvas;
    public Image          displayImage;
    public Button         nextButton;
    public Button         prevButton;
    public Transform      cameraTransform;
    public RadialMenuManager radialMenuManager;

    [Header("Tutorial Slides")]
    public List<Sprite> tutorialSlides = new List<Sprite>();

    [Header("Canvas Placement")]
    public float distanceFromFace = 1.8f;

    [Header("Input")]
    public OVRInput.Button openCloseButton = OVRInput.Button.Start;

    private bool _isOpen = false;
    private int  _currentSlide = 0;

    void Start()
    {
        ForceImageToFillCanvas();
        
        if (nextButton != null) nextButton.onClick.AddListener(OnNextClicked);
        if (prevButton != null) prevButton.onClick.AddListener(OnPrevClicked);

        tutorialCanvas.SetActive(false);
    }

    // THIS IS THE IMPORTANT PART
    private void ForceImageToFillCanvas()
    {
        if (tutorialCanvas == null || displayImage == null) return;

        // Force image to completely cover the canvas
        RectTransform imgRT = displayImage.GetComponent<RectTransform>();
        if (imgRT != null)
        {
            imgRT.anchorMin = Vector2.zero;
            imgRT.anchorMax = Vector2.one;
            imgRT.anchoredPosition = Vector2.zero;
            imgRT.sizeDelta = Vector2.zero;        // stretch fully
            imgRT.localScale = Vector3.one;
        }

        displayImage.preserveAspect = false;   // keeps image ratio nice
    }

    void Update()
    {
        if (OVRInput.GetDown(openCloseButton))
        {
            if (_isOpen) CloseCanvas();
            else         OpenCanvas();
        }

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (_isOpen) CloseCanvas();
            else         OpenCanvas();
        }
#endif
    }

    void OpenCanvas()
    {
        if (radialMenuManager != null)
            radialMenuManager.ForceClose();

        _isOpen = true;
        _currentSlide = 0;

        PositionCanvasInFrontOfFace();
        ShowSlide(_currentSlide);
        tutorialCanvas.SetActive(true);
        RefreshButtons();
    }

    void CloseCanvas()
    {
        _isOpen = false;
        tutorialCanvas.SetActive(false);
    }

    void PositionCanvasInFrontOfFace()
    {
        if (cameraTransform == null) return;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        tutorialCanvas.transform.position = cameraTransform.position + forward * distanceFromFace;
        tutorialCanvas.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }

    void OnNextClicked()
    {
        if (tutorialSlides.Count == 0) { CloseCanvas(); return; }

        _currentSlide++;
        if (_currentSlide >= tutorialSlides.Count)
        {
            CloseCanvas();
            return;
        }

        ShowSlide(_currentSlide);
        RefreshButtons();
    }

    void OnPrevClicked()
    {
        if (_currentSlide <= 0) return;
        _currentSlide--;
        ShowSlide(_currentSlide);
        RefreshButtons();
    }

    void ShowSlide(int index)
    {
        if (displayImage == null) return;
        if (index < 0 || index >= tutorialSlides.Count) return;

        displayImage.sprite = tutorialSlides[index];
    }

    void RefreshButtons()
    {
        if (prevButton != null)
            prevButton.interactable = (_currentSlide > 0);

        if (nextButton != null)
        {
            var label = nextButton.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (label != null)
            {
                bool isLast = (_currentSlide >= tutorialSlides.Count - 1);
                label.text = isLast ? "Close" : "Next >";
            }
        }
    }

    public bool IsOpen => _isOpen;
    public void ForceClose() { if (_isOpen) CloseCanvas(); }
}