using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void StartPlay()
    {
        SceneManager.LoadScene("Level1");
    }

    public void EndPlay()
    {
        SceneManager.LoadScene("GameExit");
    }

    public void GoPreferences()
    {
        SceneManager.LoadScene("Preferences");
    }
}
