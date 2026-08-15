using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class RadialMenuManagerDuplicate : MonoBehaviour
{
    [System.Serializable]
    public class Station
    {
        public string stationName;
        public Transform destinationPoint;
        public Transform facingDirection;
    }

    [Header("Stations")]
    public List<Station> stations = new List<Station>();

    [Header("Radial Menu UI")]
    public GameObject radialMenuCanvas;
    public Transform menuAnchor;

    [Header("Slice Settings")]
    public float menuSize = 380f;
    public float labelDistance = 130f;

    [Header("Colors")]
    public Color normalColor        = new Color(0.15f, 0.15f, 0.15f, 0.88f);
    public Color highlightColor     = new Color(0.2f,  0.55f, 1f,    1f);
    public Color normalTextColor    = new Color(0.85f, 0.85f, 0.85f, 1f);
    public Color highlightTextColor = Color.white;

    [Header("Sprites")]
    public Sprite circleSprite;

    // Button.Three = X (left)  → open/close
    // Button.One   = A (right) → confirm teleport
    // Button.Four  = Y (left)  → cancel / close without teleporting
    [Header("Input Buttons")]
    public OVRInput.Button openCloseButton = OVRInput.Button.Three;
    public OVRInput.Button confirmButton   = OVRInput.Button.One;
    public OVRInput.Button cancelButton    = OVRInput.Button.Four;

    [Header("Tutorial (auto-closes when radial opens)")]
    public TutorialCanvasManager tutorialCanvasManager;

    private TeleportManager _teleportManager;
    private List<Image> _sliceImages              = new List<Image>();
    private List<TextMeshProUGUI> _labelTexts     = new List<TextMeshProUGUI>();
    private RectTransform _cursorRect;

    private int    _highlightedIndex = -1;
    private bool   _menuOpen         = false;

    private float   _joystickDeadzone  = 0.28f;
    private Vector2 _cursorPosition    = Vector2.zero;
    private float   _cursorSmoothTime  = 0.08f;
    private float   _maxCursorDistance = 130f;

    // ──────────────────────────────────────────────────────────────
    void Start()
    {
        _teleportManager = FindObjectOfType<TeleportManager>();
        if (_teleportManager == null)
            Debug.LogError("[RadialMenuManager] TeleportManager not found in scene!");

        radialMenuCanvas.SetActive(false);
        BuildMenu();
    }

    void BuildMenu()
    {
        foreach (Transform child in radialMenuCanvas.transform)
            Destroy(child.gameObject);

        _sliceImages.Clear();
        _labelTexts.Clear();

        int count = stations.Count;
        if (count == 0) return;

        float sliceAngle = 360f / count;

        // Background circle
        GameObject bg = CreateUIObject("Background", radialMenuCanvas.transform);
        Image bgImg = bg.GetComponent<Image>();
        bgImg.sprite = circleSprite;
        bgImg.color  = new Color(0.08f, 0.08f, 0.08f, 0.92f);
        bgImg.GetComponent<RectTransform>().sizeDelta = new Vector2(menuSize, menuSize);

        for (int i = 0; i < count; i++)
        {
            // Slice
            GameObject sliceGO = CreateUIObject("Slice_" + i, radialMenuCanvas.transform);
            RectTransform sliceRT = sliceGO.GetComponent<RectTransform>();
            sliceRT.sizeDelta = new Vector2(menuSize, menuSize);

            Image sliceImg = sliceGO.GetComponent<Image>();
            sliceImg.sprite     = circleSprite;
            sliceImg.color      = normalColor;
            sliceImg.type       = Image.Type.Filled;
            sliceImg.fillMethod = Image.FillMethod.Radial360;
            sliceImg.fillOrigin = 0;
            sliceImg.fillAmount = (1f / count) - 0.008f;

            sliceGO.transform.localRotation = Quaternion.Euler(0f, 0f, -(i * sliceAngle) + 90f);
            _sliceImages.Add(sliceImg);

            // Label
            float centreAngleDeg = 90f - (i * sliceAngle + sliceAngle / 2f);
            float centreAngleRad = centreAngleDeg * Mathf.Deg2Rad;
            Vector2 labelPos = new Vector2(
                Mathf.Cos(centreAngleRad),
                Mathf.Sin(centreAngleRad)
            ) * labelDistance;

            GameObject labelGO = new GameObject("Label_" + i,
                typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGO.transform.SetParent(radialMenuCanvas.transform, false);

            RectTransform labelRT = labelGO.GetComponent<RectTransform>();
            labelRT.sizeDelta        = new Vector2(100f, 44f);
            labelRT.anchoredPosition = labelPos;
            labelRT.anchorMin        = new Vector2(0.5f, 0.5f);
            labelRT.anchorMax        = new Vector2(0.5f, 0.5f);
            labelRT.pivot            = new Vector2(0.5f, 0.5f);

            TextMeshProUGUI tmp = labelGO.GetComponent<TextMeshProUGUI>();
            tmp.text               = stations[i].stationName;
            tmp.fontSize           = 16f;
            tmp.fontStyle          = FontStyles.Bold;
            tmp.alignment          = TextAlignmentOptions.Center;
            tmp.color              = normalTextColor;
            tmp.enableWordWrapping = true;
            tmp.overflowMode       = TextOverflowModes.Truncate;

            _labelTexts.Add(tmp);
        }

        // Center circle
        GameObject center = CreateUIObject("Center", radialMenuCanvas.transform);
        Image centerImg = center.GetComponent<Image>();
        centerImg.sprite = circleSprite;
        centerImg.color  = new Color(0.04f, 0.04f, 0.04f, 1f);
        centerImg.GetComponent<RectTransform>().sizeDelta = new Vector2(88f, 88f);

        // Cursor dot
        GameObject cursorGO = CreateUIObject("Cursor", radialMenuCanvas.transform);
        Image cursorImg = cursorGO.GetComponent<Image>();
        cursorImg.sprite = circleSprite;
        cursorImg.color  = new Color(1f, 1f, 1f, 0.95f);
        _cursorRect = cursorGO.GetComponent<RectTransform>();
        _cursorRect.sizeDelta = new Vector2(24f, 24f);
    }

    GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        return go;
    }

    // ──────────────────────────────────────────────────────────────
    void Update()
    {
        bool openPressed    = OVRInput.GetDown(openCloseButton);
        bool confirmPressed = OVRInput.GetDown(confirmButton);
        bool cancelPressed  = OVRInput.GetDown(cancelButton);

        Vector2 joy = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
        if (joy.magnitude < _joystickDeadzone)
            joy = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick);

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.M))      openPressed    = true;
        if (Input.GetKeyDown(KeyCode.Return)) confirmPressed = true;
        if (Input.GetKeyDown(KeyCode.Escape)) cancelPressed  = true;

        Vector2 keyJoy = Vector2.zero;
        if (Input.GetKey(KeyCode.LeftArrow))  keyJoy.x = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) keyJoy.x =  1f;
        if (Input.GetKey(KeyCode.UpArrow))    keyJoy.y =  1f;
        if (Input.GetKey(KeyCode.DownArrow))  keyJoy.y = -1f;
        if (keyJoy.magnitude > 0.1f) joy = keyJoy;
#endif

        if (openPressed)
        {
            if (_menuOpen) CloseMenu();
            else           OpenMenu();
        }

        if (!_menuOpen) return;

        if (cancelPressed) { CloseMenu(); return; }

        if (confirmPressed)
        {
            if (_highlightedIndex >= 0) Teleport(_highlightedIndex);
            else                        CloseMenu();
            return;
        }

        if (joy.magnitude > _joystickDeadzone)
        {
            Vector2 targetCursor = new Vector2(-joy.x, joy.y) * _maxCursorDistance;
            _cursorPosition = Vector2.Lerp(
                _cursorPosition, targetCursor,
                Time.deltaTime / _cursorSmoothTime
            );

            if (_cursorRect != null)
                _cursorRect.anchoredPosition = _cursorPosition;

            int newIndex = GetClosestSliceIndex(_cursorPosition);
            if (newIndex != _highlightedIndex)
            {
                _highlightedIndex = newIndex;
                HighlightSlice(_highlightedIndex);
            }
        }
        // Joystick at rest → highlight stays, cursor stays, nothing fires
    }

    int GetClosestSliceIndex(Vector2 cursorPos)
    {
        if (stations.Count == 0) return 0;

        float angle = Mathf.Atan2(cursorPos.y, cursorPos.x) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;

        float sliceAngle = 360f / stations.Count;
        int index = Mathf.FloorToInt(angle / sliceAngle) % stations.Count;
        return index;
    }

    void OpenMenu()
    {
        if (tutorialCanvasManager != null)
            tutorialCanvasManager.ForceClose();

        _menuOpen         = true;
        _highlightedIndex = -1;
        _cursorPosition   = Vector2.zero;

        radialMenuCanvas.transform.position = menuAnchor.position;
        radialMenuCanvas.transform.rotation = menuAnchor.rotation;
        radialMenuCanvas.SetActive(true);

        HighlightSlice(-1);
    }

    void CloseMenu()
    {
        _menuOpen         = false;
        _highlightedIndex = -1;
        _cursorPosition   = Vector2.zero;
        radialMenuCanvas.SetActive(false);
    }

    void HighlightSlice(int index)
    {
        for (int i = 0; i < _sliceImages.Count; i++)
        {
            bool active = (i == index);
            _sliceImages[i].color = active ? highlightColor : normalColor;

            if (i < _labelTexts.Count)
                _labelTexts[i].color = active ? highlightTextColor : normalTextColor;
        }
    }

    void Teleport(int index)
    {
        if (index < 0 || index >= stations.Count) return;
        if (_teleportManager == null)
        {
            Debug.LogError("[RadialMenuManager] Cannot teleport — TeleportManager is null.");
            CloseMenu();
            return;
        }

        var s = stations[index];
        _teleportManager.TeleportTo(s.destinationPoint.position, s.facingDirection.forward);
        CloseMenu();
    }

    // ── Public so TutorialCanvasManager can close this ────────────
    public bool IsOpen    => _menuOpen;
    public void ForceClose() { if (_menuOpen) CloseMenu(); }

#if UNITY_EDITOR
    void OnGUI()
    {
        if (!Application.isPlaying) return;
        GUI.Box(new Rect(10, 10, 220, 90), "Radial Menu Debug");
        GUI.Label(new Rect(20, 30, 200, 20), "M = open/close");
        GUI.Label(new Rect(20, 50, 200, 20), "Arrow keys = navigate");
        GUI.Label(new Rect(20, 70, 200, 20), "Enter = confirm  |  Esc = cancel");
    }
    // OnValidate REMOVED — it called Destroy() in edit mode which crashes on Quest build
#endif
}