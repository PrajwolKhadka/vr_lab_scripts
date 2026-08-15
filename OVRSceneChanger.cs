using UnityEngine;
using UnityEngine.SceneManagement;

public class OVRSceneChanger : MonoBehaviour
{
    public void LoadSceneByName(string sceneName)
    {
        Debug.Log("Trying to load: " + sceneName);
        SceneManager.LoadScene(sceneName);
    }
}
