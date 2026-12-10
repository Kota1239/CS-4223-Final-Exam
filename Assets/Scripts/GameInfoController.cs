using UnityEngine;
using TMPro;
using System;

public class GameInfoController : MonoBehaviour
{
    public TMP_Text NameText;
    public TMP_Text LivesText;
    public TMP_Text Score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NameText.text = Preferences.GetNamePref();
    }

    // Update is called once per frame
    void Update()
    {
        LivesText.text = "Lives: " + Convert.ToString(Preferences.GetCurrentLivesPref());
        Score.text = "Score: " + Convert.ToString(Preferences.GetCurrentScore());
    }
}
