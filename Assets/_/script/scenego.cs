using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneGo : MonoBehaviour
{
    public void Go(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}