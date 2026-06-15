using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    [SerializeField] Camera mainCam;
    [SerializeField] Camera hintCam;
    public void Hint()
    {
        mainCam.enabled = !mainCam.enabled;
        hintCam.enabled = !hintCam.enabled;
    }

    public void Reset()
    {
        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        UnityEngine.SceneManagement.SceneManager.LoadScene(currentSceneName);
        Time.timeScale = 1;
    }
}
