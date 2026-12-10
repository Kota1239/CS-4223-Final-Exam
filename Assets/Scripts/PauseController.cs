using UnityEngine;

public class PauseController : MonoBehaviour
{
    GameObject pauseText;

    bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseText = GameObject.Find("PauseText");
        pauseText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Pause"))
        {
            if (isPaused == false)
            {
                Time.timeScale = 0;
                isPaused = true;
                pauseText.SetActive(true);
            }

            else if (isPaused == true)
            {
                Time.timeScale = 1;
                isPaused = false;
                pauseText.SetActive(false);
            }
        }
    }
}
