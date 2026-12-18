using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The level HUD (Canvas prefab): the level name at the top, the run time, the "Level Complete" text and the black fade
/// that opens every level.
/// (2026-12-17 #STRANDED-SCENES1) The level name is the scene's name without its number ("Level 01", as before the scene
/// files got their numbers).
/// (2026-12-17 #STRANDED-FADE1) Leo: "a 0! ... mejor pone un slider". The fade from black stopped at 10% (alpha < 0.1),
/// so every level stayed a little darker. It now ends at StrandedInTheDepthsSettings > Levels > Level Darkness (0 by
/// default = no darkness; 0.1 = as in v2.0), and after the fade the black follows that slider live, so a change in the
/// Inspector shows at once. ReplayFadeFromBlack (the settings' "Test the fade" button) plays it again. The fade to black
/// (before the next level) goes all the way to 1 (it stopped at 90%).
/// </summary>
public class UIController : MonoBehaviour
{
    public static UIController instance;
    [Tooltip("HUD text with the level's name (the scene's name without its number).")]
    public Text levelText;
    [Tooltip("Full-screen black Image of the fade.")]
    public Image fadeScreen;
    [Tooltip("How fast the fade goes: alpha per second.")]
    public float fadeSpeed = 1.5f;
    [Tooltip("Read-out (Play): a fade to black is running.")]
    public bool shouldFadeToBlack;
    [Tooltip("Read-out (Play): a fade from black is running (every level opens with one).")]
    public bool shouldFadeFromBlack;
    [Tooltip("The \"Level Complete\" text, shown when the rocket lands on the Finish pad.")]
    public GameObject levelCompleteText;
    [Tooltip("HUD text with the run time (Timer writes it).")]
    public Text timeInLevelText;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateLevelCount();
        FadeFromBlack();
    }

    void Update()
    {
        if (shouldFadeToBlack && fadeScreen != null)
        {
            fadeScreen.color = new Color(fadeScreen.color.r, fadeScreen.color.g, fadeScreen.color.b, Mathf.MoveTowards(fadeScreen.color.a, 1f, fadeSpeed * Time.deltaTime));
            if (fadeScreen.color.a >= 1f)   // (#STRANDED-FADE1) was > 0.9
                shouldFadeToBlack = false;
            return;
        }

        if (fadeScreen == null)
            return;

        float darkness = StrandedInTheDepthsSettings.LevelDarkness;
        if (shouldFadeFromBlack)
        {
            fadeScreen.color = new Color(fadeScreen.color.r, fadeScreen.color.g, fadeScreen.color.b, Mathf.MoveTowards(fadeScreen.color.a, darkness, fadeSpeed * Time.deltaTime));
            if (Mathf.Approximately(fadeScreen.color.a, darkness))   // (#STRANDED-FADE1) was a < 0.1: the level stayed 10% dark
                shouldFadeFromBlack = false;
        }
        else if (fadeScreen.color.a < 1f && !Mathf.Approximately(fadeScreen.color.a, darkness))
        {
            // (#STRANDED-FADE1) The fade is over: the black follows the slider live. A full black (the end of the level,
            // before the next scene loads) is left alone.
            fadeScreen.color = new Color(fadeScreen.color.r, fadeScreen.color.g, fadeScreen.color.b, darkness);
        }
    }

    /// <summary>(#STRANDED-FADE1) Plays the level's fade from black again, from full black (the settings' "Test the fade").</summary>
    public void ReplayFadeFromBlack()
    {
        if (fadeScreen == null)
            return;
        fadeScreen.color = new Color(fadeScreen.color.r, fadeScreen.color.g, fadeScreen.color.b, 1f);
        FadeFromBlack();
        GameDiagnostics.Event("Level", "Fade from black replayed (Level Darkness " + StrandedInTheDepthsSettings.LevelDarkness.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + ")");
    }

    public void UpdateLevelCount()
    {
        if (levelText != null)
            levelText.text = StrandedScenes.Current;
    }

    public void FadeToBlack()
    {
        shouldFadeToBlack = true;
        shouldFadeFromBlack = false;
    }

    public void FadeFromBlack()
    {
        shouldFadeFromBlack = true;
        shouldFadeToBlack = false;
    }
}
