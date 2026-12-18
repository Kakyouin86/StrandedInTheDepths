using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// (2026-12-17 #STRANDED-SCENES1) The scene files carry their build number, as in the other games ("03 - Level 01"), but
/// the game still speaks of "Level 01": the level name on the HUD, the saved level times and every scene name typed in a
/// scene or prefab (Next Scene, Start Scene, Main Menu, Scene Name) are read WITHOUT the number. A name with its number
/// works too. Nothing to place in a scene.
/// </summary>
public static class StrandedScenes
{
    private static readonly Regex NumberPrefix = new Regex(@"^\d+\s*-\s*");

    /// <summary>"03 - Level 01" → "Level 01"; a name without a number stays as it is.</summary>
    public static string BaseName(string sceneName)
    {
        return string.IsNullOrEmpty(sceneName) ? "" : NumberPrefix.Replace(sceneName, "");
    }

    /// <summary>The active scene's name without its number ("Level 01").</summary>
    public static string Current { get { return BaseName(SceneManager.GetActiveScene().name); } }

    /// <summary>True when <paramref name="scene"/> is the scene called <paramref name="name"/>, with or without numbers.</summary>
    public static bool Is(Scene scene, string name)
    {
        return BaseName(scene.name) == BaseName(name);
    }

    /// <summary>Build index of the scene called <paramref name="name"/> (with or without its number); -1 = not in the build.</summary>
    public static int BuildIndexOf(string name)
    {
        string wanted = BaseName(name);
        int count = SceneManager.sceneCountInBuildSettings;
        for (int i = 0; i < count; i++)
        {
            string file = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            if (file == name || BaseName(file) == wanted)
                return i;
        }
        return -1;
    }

    /// <summary>Loads the scene called <paramref name="name"/> (with or without its number).</summary>
    public static void Load(string name)
    {
        int index = BuildIndexOf(name);
        if (index >= 0)
            SceneManager.LoadScene(index);
        else
            SceneManager.LoadScene(name);   // not in the build: Unity says so in the Console
    }

    /// <summary>Loads the scene called <paramref name="name"/> in the background (with or without its number).</summary>
    public static AsyncOperation LoadAsync(string name)
    {
        int index = BuildIndexOf(name);
        return index >= 0 ? SceneManager.LoadSceneAsync(index) : SceneManager.LoadSceneAsync(name);
    }
}

/// <summary>
/// (2026-12-17 #STRANDED-PREFS1) The run's numbers, kept in PlayerPrefs: the time of each level ("Level 01" to "Level 07",
/// the run time when it was finished), the running time ("score") and the deaths ("crash"). A new game, and Level 01
/// opened fresh, start them again from 0. Before, the game called PlayerPrefs.DeleteAll(), which also wiped Unity's own
/// saved values (the window size and full screen of the desktop builds), and did it again on every reload of Level 01
/// (a crash there gave the death back and started the time again).
/// </summary>
public static class StrandedRun
{
    /// <summary>The running time of the run, saved by the Timer on every scene change.</summary>
    public const string TimeKey = "score";
    /// <summary>The deaths of the run, saved by the Collision Handler on every scene change.</summary>
    public const string DeathsKey = "crash";

    /// <summary>Every key the game ever wrote, the old ones too (highscore, CurrentLevel, *_unlocked).</summary>
    public static void Reset(string why)
    {
        PlayerPrefs.DeleteKey(TimeKey);
        PlayerPrefs.DeleteKey(DeathsKey);
        PlayerPrefs.DeleteKey("highscore");
        PlayerPrefs.DeleteKey("CurrentLevel");
        for (int i = 1; i <= 10; i++)
            PlayerPrefs.DeleteKey("Level " + i.ToString("00"));
        int count = SceneManager.sceneCountInBuildSettings;
        for (int i = 0; i < count; i++)
        {
            string file = System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            PlayerPrefs.DeleteKey(file + "_unlocked");
            PlayerPrefs.DeleteKey(StrandedScenes.BaseName(file) + "_unlocked");
        }
        PlayerPrefs.Save();
        GameDiagnostics.Event("Run", "Reset (" + why + "): level times, run time and deaths back to 0");
    }

    /// <summary>"1:05.23": minutes, seconds with two decimals, always with a dot.</summary>
    public static string FormatTime(float seconds)
    {
        int hundredths = Mathf.FloorToInt(Mathf.Max(0f, seconds) * 100f);   // floor: 59.999 is 0:59.99, never 0:60.00
        int minutes = hundredths / 6000;
        int secs = hundredths % 6000 / 100;
        return minutes + ":" + secs.ToString("00") + "." + (hundredths % 100).ToString("00");
    }

    /// <summary>"12.34": seconds with two decimals, always with a dot (the Final Score table).</summary>
    public static string FormatSeconds(float seconds)
    {
        return seconds.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
    }
}
