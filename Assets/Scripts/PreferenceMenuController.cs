using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class PreferenceMenuController : MonoBehaviour
{
    public TMP_Text playerNameInput;
    public TMP_Text playerNamePlaceholder;
    public Slider barrelSpeedInput;
    public TMP_Text barrelSpeedPlaceholder;
    public Slider barrelFrequencyInput;
    public TMP_Text barrelFrequencyPlaceholder;
    public Slider livesInput;
    public TMP_Text livesPlaceholder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerNamePlaceholder.text = Preferences.GetNamePref();
        barrelSpeedPlaceholder.text = Convert.ToString(Preferences.GetBarrelSpeedPref());
        barrelSpeedInput.value = Preferences.GetBarrelSpeedPref();
        barrelFrequencyPlaceholder.text = Convert.ToString(Preferences.GetBarrelTimePref());
        barrelFrequencyInput.value = Preferences.GetBarrelTimePref();
        livesPlaceholder.text = Convert.ToString(Preferences.GetLivesPref());
        livesInput.value = Preferences.GetLivesPref();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void updatePlayerName()
    {
        Preferences.SetNamePref(playerNameInput.text);
        playerNamePlaceholder.text = Preferences.GetNamePref();
    }

    public void updateBarrelSpeed()
    {
        Preferences.SetBarrelSpeedPref(Convert.ToInt32(barrelSpeedInput.value));
        barrelSpeedPlaceholder.text = Convert.ToString(Preferences.GetBarrelSpeedPref());
    }

    public void updateBarrelFrequency()
    {
        Preferences.SetBarrelTimePref(Convert.ToInt32(barrelFrequencyInput.value));
        barrelFrequencyPlaceholder.text = Convert.ToString(Preferences.GetBarrelTimePref());
    }

    public void updateLives()
    {
        Preferences.SetLivesPref(Convert.ToInt32(livesInput.value));
        livesPlaceholder.text = Convert.ToString(Preferences.GetLivesPref());
    }
}
