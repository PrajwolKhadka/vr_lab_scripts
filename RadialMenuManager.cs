// using UnityEngine;
// using UnityEngine.UI;
// using TMPro;
// using System.Collections.Generic;

// public class RadialMenuManager : MonoBehaviour
// {
//     [System.Serializable]
//     public class Station
//     {
//         public string stationName;
//         public Transform destinationPoint;
//         public Transform facingDirection;
//     }

//     [Header("Stations")]
//     public List<Station> stations = new List<Station>();

//     [Header("Radial Menu UI")]
//     public GameObject radialMenuCanvas;
//     public Transform menuAnchor;

//     [Header("Slice Settings")]
//     public float menuSize = 380f;
//     public float labelDistance = 130f;

//     [Header("Colors")]
//     public Color normalColor = new Color(0.15f, 0.15f, 0.15f, 0.88f);
//     // public Color highlightColor = new Color(0.2f, 0.55f, 1f, 1f);
//     public Color normalTextColor = new Color(0.85f, 0.85f, 0.85f, 1f);
//     public Color highlightTextColor = Color.white;

//     [Header("Sprites")]
//     public Sprite circleSprite;

//     [Header("Input Buttons")]
//     public OVRInput.Button openCloseButton = OVRInput.Button.Three;
//     public OVRInput.Button confirmButton = OVRInput.Button.One;
//     public OVRInput.Button cancelButton = OVRInput.Button.Four;

//     [Header("Tutorial Integration")]
//     public TutorialCanvasManager tutorialCanvasManager;

//     [Header("Managers")]
//     public TeleportManager teleportManager;

//     // Private
//     private List<Image> _sliceImages = new List<Image>();
//     private List<TextMeshProUGUI> _labelTexts = new List<TextMeshProUGUI>();
//     private RectTransform _cursorRect;

//     private int _highlightedIndex = -1;
//     private bool _menuOpen = false;

//     private float _joystickDeadzone = 0.28f;
//     private Vector2 _cursorPosition = Vector2.zero;
//     private float _cursorSmoothTime = 0.08f;
//     private float _maxCursorDistance = 130f;

//     void Start()
//     {
//         if (teleportManager == null)
//             teleportManager = FindObjectOfType<TeleportManager>();

//         if (teleportManager == null)
//             Debug.LogError("[RadialMenuManager] TeleportManager is missing! Assign it in Inspector.");

//         radialMenuCanvas.SetActive(false);
//         // BuildMenu();
//         if (radialMenuCanvas.transform.childCount == 0)
//         BuildMenu();
//     }

//     void BuildMenu()
//     {
//         // Clear previous
//         foreach (Transform child in radialMenuCanvas.transform)
//             Destroy(child.gameObject);

//         _sliceImages.Clear();
//         _labelTexts.Clear();

//         int count = stations.Count;
//         if (count == 0) return;

//         float sliceAngle = 360f / count;

//         // Background
//         CreateBackground(sliceAngle);

//         for (int i = 0; i < count; i++)
//         {
//             // Slice
//             CreateSlice(i, sliceAngle);

//             // Label
//             CreateLabel(i, sliceAngle);
//         }

//         CreateCenterCircle();
//         CreateCursor();

//         DebugSliceCenters();
//     }

//     void CreateBackground(float sliceAngle)
//     {
//         GameObject bg = CreateUIObject("Background");
//         Image img = bg.GetComponent<Image>();
//         img.sprite = circleSprite;
//         img.color = new Color(0.08f, 0.08f, 0.08f, 0.92f);
//         img.GetComponent<RectTransform>().sizeDelta = new Vector2(menuSize, menuSize);
//     }

//     void CreateSlice(int i, float sliceAngle)
//     {
//         GameObject sliceGO = CreateUIObject("Slice_" + i);
//         RectTransform rt = sliceGO.GetComponent<RectTransform>();
//         rt.sizeDelta = new Vector2(menuSize, menuSize);

//         Image img = sliceGO.GetComponent<Image>();
//         img.sprite = circleSprite;
//         img.color = normalColor;
//         img.type = Image.Type.Filled;
//         img.fillMethod = Image.FillMethod.Radial360;
//         img.fillOrigin = 0;
//         img.fillAmount = (1f / stations.Count) - 0.005f;

//         sliceGO.transform.localRotation = Quaternion.Euler(0, 0, -(i * sliceAngle) + 90f);

//         _sliceImages.Add(img);
//     }

//     // void CreateLabel(int i, float sliceAngle)
//     // {
//     //     float centerAngleDeg = 90f - (i * sliceAngle + sliceAngle / 2f);
//     //     float centerAngleRad = centerAngleDeg * Mathf.Deg2Rad;

//     //     Vector2 pos = new Vector2(Mathf.Cos(centerAngleRad), Mathf.Sin(centerAngleRad)) * labelDistance;

//     //     GameObject labelGO = new GameObject("Label_" + i, typeof(RectTransform), typeof(TextMeshProUGUI));
//     //     labelGO.transform.SetParent(radialMenuCanvas.transform, false);

//     //     RectTransform rt = labelGO.GetComponent<RectTransform>();
//     //     rt.sizeDelta = new Vector2(120f, 50f);
//     //     rt.anchoredPosition = pos;
//     //     rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);

//     //     TextMeshProUGUI tmp = labelGO.GetComponent<TextMeshProUGUI>();
//     //     tmp.text = stations[i].stationName;
//     //     tmp.fontSize = 16f;
//     //     tmp.fontStyle = FontStyles.Bold;
//     //     tmp.alignment = TextAlignmentOptions.Center;
//     //     tmp.color = normalTextColor;
//     //     tmp.enableWordWrapping = true;

//     //     _labelTexts.Add(tmp);
//     // }
//     void CreateLabel(int i, float sliceAngle)
//     {
//     float centerAngleDeg = 90f - (i * sliceAngle) + (sliceAngle / 2f);
//     float centerAngleRad = centerAngleDeg * Mathf.Deg2Rad;

//     Vector2 pos = new Vector2(Mathf.Cos(centerAngleRad), Mathf.Sin(centerAngleRad)) * labelDistance;

//     GameObject labelGO = new GameObject("Label_" + i, typeof(RectTransform), typeof(TextMeshProUGUI));
//     labelGO.transform.SetParent(radialMenuCanvas.transform, false);

//     RectTransform rt = labelGO.GetComponent<RectTransform>();
//     rt.sizeDelta = new Vector2(150f, 70f); // wider and taller
//     rt.anchoredPosition = pos;
//     rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);

//     TextMeshProUGUI tmp = labelGO.GetComponent<TextMeshProUGUI>();
//     tmp.text = stations[i].stationName;
//     tmp.fontSize = 13f; // smaller to fit 5 stations
//     tmp.fontStyle = FontStyles.Bold;
//     tmp.alignment = TextAlignmentOptions.Center;
//     tmp.color = normalTextColor;
//     tmp.enableWordWrapping = true;

//     _labelTexts.Add(tmp);
//     }   

//     void CreateCenterCircle()
//     {
//         GameObject center = CreateUIObject("Center");
//         Image img = center.GetComponent<Image>();
//         img.sprite = circleSprite;
//         img.color = new Color(0.04f, 0.04f, 0.04f, 1f);
//         img.GetComponent<RectTransform>().sizeDelta = new Vector2(88f, 88f);
//     }

//     void CreateCursor()
//     {
//         GameObject cursorGO = CreateUIObject("Cursor");
//         Image img = cursorGO.GetComponent<Image>();
//         img.sprite = circleSprite;
//         img.color = new Color(0.2f, 0.55f, 1f, 1f); // blue
//         _cursorRect = cursorGO.GetComponent<RectTransform>();
//         _cursorRect.sizeDelta = new Vector2(40f, 40f); // bigger
//     }

//     GameObject CreateUIObject(string name)
//     {
//         GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
//         go.transform.SetParent(radialMenuCanvas.transform, false);
//         go.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
//         return go;
//     }

//     void DebugSliceCenters()
//     {
//         float sliceAngle = 360f / stations.Count;
//         for (int i = 0; i < stations.Count; i++)
//         {
//             float center = 90f - (i * sliceAngle + sliceAngle * 0.5f);
//             center = (center + 360f) % 360f;
//             Debug.Log($"Slice {i} ({stations[i].stationName}) center angle: {center:F1}°");
//         }
//     }

//     // ──────────────────────────────────────────────────────────────

//     void Update()
//     {
//         HandleInput();
//     }

//     void HandleInput()
//     {
//         bool openPressed = OVRInput.GetDown(openCloseButton);
//         bool confirmPressed = OVRInput.GetDown(confirmButton);
//         bool cancelPressed = OVRInput.GetDown(cancelButton);

//         Vector2 joy = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
//         if (joy.magnitude < _joystickDeadzone)
//             joy = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick);

// #if UNITY_EDITOR
//         if (Input.GetKeyDown(KeyCode.M)) openPressed = true;
//         if (Input.GetKeyDown(KeyCode.Return)) confirmPressed = true;
//         if (Input.GetKeyDown(KeyCode.Escape)) cancelPressed = true;

//         Vector2 keyJoy = Vector2.zero;
//         if (Input.GetKey(KeyCode.LeftArrow)) keyJoy.x = -1f;
//         if (Input.GetKey(KeyCode.RightArrow)) keyJoy.x = 1f;
//         if (Input.GetKey(KeyCode.UpArrow)) keyJoy.y = 1f;
//         if (Input.GetKey(KeyCode.DownArrow)) keyJoy.y = -1f;
//         if (keyJoy.magnitude > 0.1f) joy = keyJoy;
// #endif

//         if (openPressed)
//         {
//             if (_menuOpen) CloseMenu();
//             else OpenMenu();
//         }

//         if (!_menuOpen) return;

//         if (cancelPressed) { CloseMenu(); return; }
//         if (confirmPressed)
//         {
//             if (_highlightedIndex >= 0) Teleport(_highlightedIndex);
//             else CloseMenu();
//             return;
//         }

//         if (joy.magnitude > _joystickDeadzone)
//         {
//             Vector2 target = joy * _maxCursorDistance;
//             _cursorPosition = Vector2.Lerp(_cursorPosition, target, Time.deltaTime / _cursorSmoothTime);
//             _cursorRect.anchoredPosition = _cursorPosition;

//             int newIndex = GetClosestSliceIndex(_cursorPosition);
//             if (newIndex != _highlightedIndex)
//             {
//                 _highlightedIndex = newIndex;
//                 // HighlightSlice(_highlightedIndex);
//             }
//         }
//     }

//     // int GetClosestSliceIndex(Vector2 cursorPos)
//     // {
//     //     if (stations.Count == 0 || cursorPos.sqrMagnitude < 0.01f)
//     //         return -1;

//     //     float angle = Mathf.Atan2(cursorPos.y, cursorPos.x) * Mathf.Rad2Deg;
//     //     if (angle < 0) angle += 360f;

//     //     // Convert to match how slices are drawn (start at top, go clockwise)
//     //     float adjustedAngle = (450f - angle) % 360f;

//     //     float sliceAngle = 360f / stations.Count;
//     //     int index = Mathf.FloorToInt(adjustedAngle / sliceAngle) % stations.Count;

//     //     Debug.Log($"Angle: {angle:F1} | Adjusted: {adjustedAngle:F1} | Index: {index} | {stations[index].stationName}");
//     //     return index;
//     // }
//     int GetClosestSliceIndex(Vector2 cursorPos)
//     {
//         if (stations.Count == 0 || cursorPos.sqrMagnitude < 0.01f)
//             return -1;

//         float angle = Mathf.Atan2(cursorPos.y, cursorPos.x) * Mathf.Rad2Deg;
//         if (angle < 0) angle += 360f;

//         // Slices are drawn starting at top (90°) going clockwise
//         // So we convert: top=0, right=1, bottom=2, left=3
//         float adjustedAngle = (450f - angle) % 360f;

//         float sliceAngle = 360f / stations.Count;
//         int index = Mathf.FloorToInt(adjustedAngle / sliceAngle) % stations.Count;

//         return index;
//     }

//     void OpenMenu()
//     {
//         if (tutorialCanvasManager != null)
//             tutorialCanvasManager.ForceClose();

//         _menuOpen = true;
//         _highlightedIndex = -1;
//         _cursorPosition = Vector2.zero;

//         radialMenuCanvas.transform.position = menuAnchor.position;
//         radialMenuCanvas.transform.rotation = menuAnchor.rotation;
//         radialMenuCanvas.SetActive(true);

//         // HighlightSlice(-1);
//     }

//     void CloseMenu()
//     {
//         _menuOpen = false;
//         _highlightedIndex = -1;
//         _cursorPosition = Vector2.zero;
//         radialMenuCanvas.SetActive(false);
//     }

//     void HighlightSlice(int index)
//     {
//         for (int i = 0; i < _sliceImages.Count; i++)
//         {
//             _sliceImages[i].color = normalColor; // always normal, never highlight
//             if (i < _labelTexts.Count)
//                 _labelTexts[i].color = (i == index) ? highlightTextColor : normalTextColor;
//         }
//     }

//     void Teleport(int index)
//     {
//         if (index < 0 || index >= stations.Count) return;

//         var station = stations[index];
//         Debug.Log($"Teleporting to index {index} | name: {station.stationName} | dest: {station.destinationPoint?.name} | facing: {station.facingDirection?.name}");
//         Debug.Log($"=== TELEPORT DEBUG ===");
//         Debug.Log($"Index: {index}");
//         Debug.Log($"Station name: {station.stationName}");
//         Debug.Log($"DestinationPoint position: {station.destinationPoint.position}");
//         Debug.Log($"DestinationPoint object name: {station.destinationPoint.name}");
//         Debug.Log($"DestinationPoint parent name: {station.destinationPoint.parent.name}");

//         if (station.destinationPoint == null || station.facingDirection == null)
//         {
//             Debug.LogError($"Station {station.stationName} is missing destination or facing point!");
//             CloseMenu();
//             return;
//         }

//         teleportManager?.TeleportTo(station.destinationPoint.position, station.facingDirection.forward);
//         CloseMenu();
//     }

//     public bool IsOpen => _menuOpen;
//     public void ForceClose() { if (_menuOpen) CloseMenu(); }

//     void OnValidate()
//     {
//         if (Application.isPlaying) return;
//         if (radialMenuCanvas == null) return;
//         if (circleSprite == null) return;
//         if (stations.Count == 0) return;

//         UnityEditor.EditorApplication.delayCall += () =>
//         {
//             if (radialMenuCanvas == null) return;
            
//             // Clear all children
//             while (radialMenuCanvas.transform.childCount > 0)
//                 DestroyImmediate(radialMenuCanvas.transform.GetChild(0).gameObject);
            
//             _sliceImages.Clear();
//             _labelTexts.Clear();
            
//             BuildMenu();
//         };
//     } 
// }

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class RadialMenuManager : MonoBehaviour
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
    public float menuSize = 420f;
    public float labelDistance = 155f;

    [Header("Colors")]
    public Color normalColor = new Color(0.15f, 0.15f, 0.15f, 0.88f);
    public Color normalTextColor = new Color(0.85f, 0.85f, 0.85f, 1f);
    public Color highlightTextColor = Color.white;

    [Header("Sprites")]
    public Sprite circleSprite;

    [Header("Input Buttons")]
    public OVRInput.Button openCloseButton = OVRInput.Button.Three;
    public OVRInput.Button confirmButton = OVRInput.Button.Two;
    public OVRInput.Button cancelButton = OVRInput.Button.Four;

    [Header("Tutorial Integration")]
    public TutorialCanvasManager tutorialCanvasManager;

    [Header("Managers")]
    public TeleportManager teleportManager;

    // Public so editor script can access
    public List<Image> _sliceImages = new List<Image>();
    public List<TextMeshProUGUI> _labelTexts = new List<TextMeshProUGUI>();
    private RectTransform _cursorRect;

    private int _highlightedIndex = -1;
    private bool _menuOpen = false;

    private float _joystickDeadzone = 0.28f;
    private Vector2 _cursorPosition = Vector2.zero;
    private float _cursorSmoothTime = 0.08f;
    private float _maxCursorDistance = 130f;

    void Start()
    {
        if (teleportManager == null)
            teleportManager = FindObjectOfType<TeleportManager>();

        if (teleportManager == null)
            Debug.LogError("[RadialMenuManager] TeleportManager is missing! Assign it in Inspector.");

        radialMenuCanvas.SetActive(false);

        // Only build if not already built in editor
        if (radialMenuCanvas.transform.childCount == 0)
            BuildMenu();
        else
            RebuildReferences();
    }

    // Rebuild internal references from existing children (built in editor)
    void RebuildReferences()
    {
        _sliceImages.Clear();
        _labelTexts.Clear();

        foreach (Transform child in radialMenuCanvas.transform)
        {
            if (child.name.StartsWith("Slice_"))
            {
                Image img = child.GetComponent<Image>();
                if (img) _sliceImages.Add(img);
            }
            else if (child.name.StartsWith("Label_"))
            {
                TextMeshProUGUI tmp = child.GetComponent<TextMeshProUGUI>();
                if (tmp) _labelTexts.Add(tmp);
            }
            else if (child.name == "Cursor")
            {
                _cursorRect = child.GetComponent<RectTransform>();
            }
        }
    }

    public void BuildMenu()
    {
        // Clear previous
        while (radialMenuCanvas.transform.childCount > 0)
        {
#if UNITY_EDITOR
            DestroyImmediate(radialMenuCanvas.transform.GetChild(0).gameObject);
#else
            Destroy(radialMenuCanvas.transform.GetChild(0).gameObject);
#endif
        }

        _sliceImages.Clear();
        _labelTexts.Clear();

        int count = stations.Count;
        if (count == 0) return;

        float sliceAngle = 360f / count;

        CreateBackground(sliceAngle);

        for (int i = 0; i < count; i++)
        {
            CreateSlice(i, sliceAngle);
            CreateLabel(i, sliceAngle);
        }

        CreateCenterCircle();
        CreateCursor();
    }

    void CreateBackground(float sliceAngle)
    {
        GameObject bg = CreateUIObject("Background");
        Image img = bg.GetComponent<Image>();
        img.sprite = circleSprite;
        img.color = new Color(0.08f, 0.08f, 0.08f, 0.92f);
        img.GetComponent<RectTransform>().sizeDelta = new Vector2(menuSize, menuSize);
    }

    void CreateSlice(int i, float sliceAngle)
    {
        GameObject sliceGO = CreateUIObject("Slice_" + i);
        RectTransform rt = sliceGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(menuSize, menuSize);

        Image img = sliceGO.GetComponent<Image>();
        img.sprite = circleSprite;
        img.color = normalColor;
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Radial360;
        img.fillOrigin = 0;
        img.fillAmount = (1f / stations.Count) - 0.005f;

        sliceGO.transform.localRotation = Quaternion.Euler(0, 0, -(i * sliceAngle) + 90f);

        _sliceImages.Add(img);
    }

    void CreateLabel(int i, float sliceAngle)
    {
        float centerAngleDeg = 90f - (i * sliceAngle + sliceAngle / 2f);
        float centerAngleRad = centerAngleDeg * Mathf.Deg2Rad;

        Vector2 pos = new Vector2(Mathf.Cos(centerAngleRad), Mathf.Sin(centerAngleRad)) * labelDistance;

        GameObject labelGO = new GameObject("Label_" + i, typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGO.transform.SetParent(radialMenuCanvas.transform, false);

        RectTransform rt = labelGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(150f, 70f);
        rt.anchoredPosition = pos;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);

        TextMeshProUGUI tmp = labelGO.GetComponent<TextMeshProUGUI>();
        tmp.text = stations[i].stationName;
        tmp.fontSize = 13f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = normalTextColor;
        tmp.enableWordWrapping = true;

        _labelTexts.Add(tmp);
    }

    void CreateCenterCircle()
    {
        GameObject center = CreateUIObject("Center");
        Image img = center.GetComponent<Image>();
        img.sprite = circleSprite;
        img.color = new Color(0.04f, 0.04f, 0.04f, 1f);
        img.GetComponent<RectTransform>().sizeDelta = new Vector2(88f, 88f);
    }

    void CreateCursor()
    {
        GameObject cursorGO = CreateUIObject("Cursor");
        Image img = cursorGO.GetComponent<Image>();
        img.sprite = circleSprite;
        img.color = new Color(0.2f, 0.55f, 1f, 1f);
        _cursorRect = cursorGO.GetComponent<RectTransform>();
        _cursorRect.sizeDelta = new Vector2(40f, 40f);
    }

    GameObject CreateUIObject(string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(radialMenuCanvas.transform, false);
        go.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        return go;
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        bool openPressed = OVRInput.GetDown(openCloseButton);
        bool confirmPressed = OVRInput.GetDown(confirmButton);
        bool cancelPressed = OVRInput.GetDown(cancelButton);

        Vector2 joy = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);
        if (joy.magnitude < _joystickDeadzone)
            joy = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick);

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.M)) openPressed = true;
        if (Input.GetKeyDown(KeyCode.Return)) confirmPressed = true;
        if (Input.GetKeyDown(KeyCode.Escape)) cancelPressed = true;

        Vector2 keyJoy = Vector2.zero;
        if (Input.GetKey(KeyCode.LeftArrow)) keyJoy.x = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) keyJoy.x = 1f;
        if (Input.GetKey(KeyCode.UpArrow)) keyJoy.y = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) keyJoy.y = -1f;
        if (keyJoy.magnitude > 0.1f) joy = keyJoy;
#endif

        if (openPressed)
        {
            if (_menuOpen) CloseMenu();
            else OpenMenu();
        }

        if (!_menuOpen) return;

        if (cancelPressed) { CloseMenu(); return; }
        if (confirmPressed)
        {
            if (_highlightedIndex >= 0) Teleport(_highlightedIndex);
            else CloseMenu();
            return;
        }

        if (joy.magnitude > _joystickDeadzone)
        {
            Vector2 target = joy * _maxCursorDistance;
            _cursorPosition = Vector2.Lerp(_cursorPosition, target, Time.deltaTime / _cursorSmoothTime);
            _cursorRect.anchoredPosition = _cursorPosition;

            int newIndex = GetClosestSliceIndex(_cursorPosition);
            if (newIndex != _highlightedIndex)
            {
                _highlightedIndex = newIndex;
            }
        }
    }

    int GetClosestSliceIndex(Vector2 cursorPos)
    {
        if (stations.Count == 0 || cursorPos.sqrMagnitude < 0.01f)
            return -1;

        float angle = Mathf.Atan2(cursorPos.y, cursorPos.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        float adjustedAngle = (450f - angle) % 360f;

        float sliceAngle = 360f / stations.Count;
        int index = Mathf.FloorToInt(adjustedAngle / sliceAngle) % stations.Count;

        return index;
    }

    void OpenMenu()
    {
        if (tutorialCanvasManager != null)
            tutorialCanvasManager.ForceClose();

        _menuOpen = true;
        _highlightedIndex = -1;
        _cursorPosition = Vector2.zero;

        radialMenuCanvas.transform.position = menuAnchor.position;
        radialMenuCanvas.transform.rotation = menuAnchor.rotation;
        radialMenuCanvas.SetActive(true);
    }

    void CloseMenu()
    {
        _menuOpen = false;
        _highlightedIndex = -1;
        _cursorPosition = Vector2.zero;
        radialMenuCanvas.SetActive(false);
    }

    void HighlightSlice(int index)
    {
        for (int i = 0; i < _sliceImages.Count; i++)
        {
            _sliceImages[i].color = normalColor;
            if (i < _labelTexts.Count)
                _labelTexts[i].color = (i == index) ? highlightTextColor : normalTextColor;
        }
    }

    void Teleport(int index)
    {
        if (index < 0 || index >= stations.Count) return;

        var station = stations[index];

        if (station.destinationPoint == null || station.facingDirection == null)
        {
            Debug.LogError($"Station {station.stationName} is missing destination or facing point!");
            CloseMenu();
            return;
        }

        teleportManager?.TeleportTo(station.destinationPoint.position, station.facingDirection.forward);
        CloseMenu();
    }

    public bool IsOpen => _menuOpen;
    public void ForceClose() { if (_menuOpen) CloseMenu(); }
}

#if UNITY_EDITOR
[UnityEditor.CustomEditor(typeof(RadialMenuManager))]
public class RadialMenuManagerEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        RadialMenuManager manager = (RadialMenuManager)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Build Menu", GUILayout.Height(35)))
        {
            if (manager.radialMenuCanvas == null)
            {
                Debug.LogError("Radial Menu Canvas is not assigned!");
                return;
            }

            while (manager.radialMenuCanvas.transform.childCount > 0)
                DestroyImmediate(manager.radialMenuCanvas.transform.GetChild(0).gameObject);

            manager._sliceImages.Clear();
            manager._labelTexts.Clear();
            manager.BuildMenu();

            UnityEditor.EditorUtility.SetDirty(manager.radialMenuCanvas);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
            );
        }
    }
}
#endif