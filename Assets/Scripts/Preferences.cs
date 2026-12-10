using JetBrains.Annotations;
using UnityEngine;

public class Preferences : MonoBehaviour
{
    public static string playerName = "Player";
    public static int barrelSpeed = 1;
    public static int barrelTime = 3;
    public static int lives = 3;
    public static int currentLives = 3;
    public static int currentScore = 0;

    public static void SetNamePref(string temp)
    {
        playerName = temp;
    }

    public static string GetNamePref()
    {
        return playerName;
    }

    public static void SetBarrelSpeedPref(int temp)
    {
        barrelSpeed = temp;
    }

    public static int GetBarrelSpeedPref()
    {
        return barrelSpeed;
    }

    public static void SetBarrelTimePref(int temp)
    {
        barrelTime = temp;
    }

    public static int GetBarrelTimePref()
    {
        return barrelTime;
    }

    public static void SetLivesPref(int temp)
    {
        lives = temp;
    }

    public static int GetLivesPref()
    {
        return lives;
    }

    public static void SetCurrentLivesPref(int temp)
    {
        currentLives = temp;
    }

    public static int GetCurrentLivesPref()
    {
        return currentLives;
    }

    public static void SetCurrentScore(int temp)
    {
        currentScore = temp;
    }

    public static int GetCurrentScore()
    {
        return currentScore;
    }
}
