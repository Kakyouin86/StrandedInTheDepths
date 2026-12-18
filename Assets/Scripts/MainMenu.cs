using UnityEngine;

/// <summary>
/// The main menu's buttons: Start (a new run from Start Scene) and Quit.
/// (2026-12-17 #STRANDED-PREFS1) Start resets only the run's own numbers (StrandedRun.Reset) instead of
/// PlayerPrefs.DeleteAll(), which also wiped Unity's saved window size and full screen. Quit in the Editor stops Play,
/// as in the other games (Application.Quit does nothing there, nor in the web build). The level music is removed once
/// when the menu opens (it was asked every frame).
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Tooltip("First scene of a new run (with or without its number): the controls screen, then Level 01.")]
    public string startScene;

    void Start()
    {
        if (Music.instance != null)
            Music.instance.RunDelete();
        if (Music05.instance != null)
            Music05.instance.RunDelete();
    }

    public void StartGame()
    {
        StrandedRun.Reset("new game");
        GameDiagnostics.Event("Menu", "Start: " + startScene, this);
        StrandedScenes.Load(startScene);
        if (Music.instance != null)
            Music.instance.RunDelete();
        if (Music05.instance != null)
            Music05.instance.RunDelete();
    }

    public void QuitGame()
    {
        GameDiagnostics.Event("Menu", "Quit", this);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
