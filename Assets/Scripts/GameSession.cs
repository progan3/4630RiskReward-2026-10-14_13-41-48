using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Carries run state across scenes (lives, campaign vs. single level).
/// Static, so no GameObject needed. Your per-level GameManager reads/writes this.
/// </summary>
public static class GameSession
{
    // Must match your scene names AND be in Build Settings.
    public const string MenuScene = "MainMenu";
    public const string Level1Scene = "Level1";
    public const string Level2Scene = "Level2";

    public const int StartingLives = 3;

    public static int Lives = StartingLives;

    /// <summary>True when started via "Start" (Level 1 -> Level 2). False when playing a single level.</summary>
    public static bool CampaignMode;

    public static void StartCampaign()
    {
        CampaignMode = true;
        Lives = StartingLives;
        SceneManager.LoadScene(Level1Scene);
    }

    public static void PlaySingleLevel(string sceneName)
    {
        CampaignMode = false;
        Lives = StartingLives;
        SceneManager.LoadScene(sceneName);
    }
}