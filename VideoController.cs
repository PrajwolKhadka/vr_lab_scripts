// // using UnityEngine;
// // using UnityEngine.UI;
// // using UnityEngine.Video;

// // public class VideoController : MonoBehaviour
// // {
// //     public VideoPlayer videoPlayer;           // Assign your VideoPlayer (on RawImage)
// //     // public Button resumeButton;               // Assign Resume button
// //     public Button homeButton;                 // Assign Home button

// //     public OVRInput.Button vrButton = OVRInput.Button.One; // A button

// //     private OVRSceneChanger sceneLoader;      // Your scene loader object
// //     private bool isPaused = false;

// //     void Start()
// //     {
// //         sceneLoader = FindObjectOfType<OVRSceneChanger>();
// //         if (sceneLoader == null)
// //             Debug.LogError("OVRSceneChanger not found in the scene!");

// //         // if (resumeButton != null) resumeButton.gameObject.SetActive(false);
// //         if (homeButton != null) homeButton.gameObject.SetActive(false);

// //         // if (resumeButton != null) resumeButton.onClick.AddListener(ResumeVideo);
// //     }

// //     void Update()
// //     {
// //         if (OVRInput.GetDown(vrButton))
// //         {
// //             ToggleVideoAndButtons();
// //         }
// //     }

// //     // private void ToggleVideoAndButtons()
// //     // {
// //     //     if (videoPlayer == null) return;

// //     //     if (isPaused)
// //     //     {
// //     //         videoPlayer.Play();
// //     //         if (resumeButton != null) resumeButton.gameObject.SetActive(false);
// //     //         if (homeButton != null) homeButton.gameObject.SetActive(false);
// //     //     }
// //     //     else
// //     //     {
// //     //         videoPlayer.Pause();
// //     //         if (resumeButton != null) resumeButton.gameObject.SetActive(true);
// //     //         if (homeButton != null) homeButton.gameObject.SetActive(true);
// //     //     }

// //     //     isPaused = !isPaused;
// //     // }
// // private void ToggleVideoAndButtons()
// // {
// //     if (videoPlayer == null) return;

// //     if (isPaused)
// //     {
// //         videoPlayer.Play();
// //     }
// //     else
// //     {
// //         videoPlayer.Pause();
// //     }

// //     // Show buttons only when video is paused
// //     bool showButtons = !videoPlayer.isPlaying;

// //     // if (resumeButton != null)
// //     //     resumeButton.gameObject.SetActive(showButtons);
// //     if (homeButton != null)
// //         homeButton.gameObject.SetActive(showButtons);

// //     isPaused = !isPaused;
// // }

// //     private void ResumeVideo()
// //     {
// //         if (videoPlayer != null)
// //             videoPlayer.Play();

// //         // if (resumeButton != null) resumeButton.gameObject.SetActive(false);
// //         if (homeButton != null) homeButton.gameObject.SetActive(false);

// //         isPaused = false;
// //     }
// // }


// using UnityEngine;
// using UnityEngine.UI;
// using UnityEngine.Video;

// public class VideoController : MonoBehaviour
// {
//     public VideoPlayer videoPlayer;               // Assign your VideoPlayer (on RawImage)
//     public Button homeButton;                     // Assign Home button in Inspector
//     public OVRInput.Button vrButton = OVRInput.Button.One; // A button

//     private OVRSceneChanger sceneLoader;          // Scene loader object
//     private bool isPaused = false;

//     private float inputCooldown = 0.3f;           // Prevent accidental double toggle
//     private float lastInputTime = -1f;

//     void Start()
//     {
//         sceneLoader = FindObjectOfType<OVRSceneChanger>();
//         if (sceneLoader == null)
//             Debug.LogError("OVRSceneChanger not found in the scene!");

//         if (homeButton != null)
//         {
//             homeButton.gameObject.SetActive(false);
//             homeButton.onClick.AddListener(GoToHome);
//         }
//     }

//     void Update()
//     {
//         if (Time.time - lastInputTime < inputCooldown) return;

//         if (OVRInput.GetDown(vrButton) && !isPaused)
//         {
//             ToggleVideoAndButtons();
//             lastInputTime = Time.time;
//         }
//     }

//     private void ToggleVideoAndButtons()
//     {
//         if (videoPlayer == null) return;

//         videoPlayer.Pause();
//         isPaused = true;

//         if (homeButton != null)
//             homeButton.gameObject.SetActive(true);
//     }

//     private void ResumeVideo()
//     {
//         if (videoPlayer != null)
//             videoPlayer.Play();

//         if (homeButton != null)
//             homeButton.gameObject.SetActive(false);

//         isPaused = false;
//     }

//     private void GoToHome()
//     {
//         if (sceneLoader != null)
//         {
//             sceneLoader.LoadSceneByName("HomeScene"); // or use variable if dynamic
//         }
//         else
//         {
//             Debug.LogError("SceneLoader is null!");
//         }
//     }
// }


using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;               // Assign your VideoPlayer
    public Button resumeButton;                   // Assign Resume button
    public Button homeButton;                     // Assign Home button
    public OVRInput.Button vrButton = OVRInput.Button.One; // A button to toggle

    private OVRSceneChanger sceneLoader;          // Scene loader
    private bool isPaused = false;

    private float inputCooldown = 0.3f;           // Time delay to prevent double input
    private float lastInputTime = -1f;

    void Start()
    {
        sceneLoader = FindObjectOfType<OVRSceneChanger>();
        if (sceneLoader == null)
            Debug.LogError("OVRSceneChanger not found in the scene!");

        if (resumeButton != null)
        {
            resumeButton.gameObject.SetActive(false);
            resumeButton.onClick.AddListener(ResumeVideo);
        }

        if (homeButton != null)
        {
            homeButton.gameObject.SetActive(false);
            homeButton.onClick.AddListener(GoToHome);
        }
    }

    void Update()
    {
        // Only respond if video is playing and cooldown passed
        if (Time.time - lastInputTime < inputCooldown || isPaused)
            return;

        if (OVRInput.GetDown(vrButton))
        {
            PauseVideoAndShowButtons();
            lastInputTime = Time.time;
        }
    }

    private void PauseVideoAndShowButtons()
    {
        if (videoPlayer == null) return;

        videoPlayer.Pause();
        isPaused = true;

        if (resumeButton != null) resumeButton.gameObject.SetActive(true);
        if (homeButton != null) homeButton.gameObject.SetActive(true);
    }

    private void ResumeVideo()
    {
        if (videoPlayer != null)
            videoPlayer.Play();

        if (resumeButton != null) resumeButton.gameObject.SetActive(false);
        if (homeButton != null) homeButton.gameObject.SetActive(false);

        isPaused = false;
    }

    private void GoToHome()
    {
        if (sceneLoader != null)
        {
            sceneLoader.LoadSceneByName("HomeScene"); // Use correct scene name
        }
        else
        {
            Debug.LogError("SceneLoader is null!");
        }
    }
}
