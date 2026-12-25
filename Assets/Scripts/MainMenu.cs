using System.Collections;
using UnityEngine;

/// <summary>
/// The main menu's buttons: Start (a new run from Start Scene) and Quit.
/// (2026-12-17 #STRANDED-PREFS1) Start resets only the run's own numbers (StrandedRun.Reset) instead of
/// PlayerPrefs.DeleteAll(), which also wiped Unity's saved window size and full screen. Quit in the Editor stops Play,
/// as in the other games (Application.Quit does nothing there). The level music is removed once
/// when the menu opens (it was asked every frame).
/// (2026-12-24 #WEB-EXIT1) In the web build Quit goes back to the logo: a page cannot quit, and Application.Quit left it dead.
/// (2026-12-24 #STRANDED-MENUKEYS1) Quit waits until its click is heard.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Tooltip("First scene of a new run (with or without its number): the controls screen, then Level 01.")]
    public string startScene;

    private const float ClickTime = 0.4f;   // the click of Quit is heard before the game closes
    private bool loading;

    void Start()
    {
        if (Music.instance != null)
            Music.instance.RunDelete();
        if (Music05.instance != null)
            Music05.instance.RunDelete();
    }

    public void StartGame()
    {
        if (loading)
            return;
        loading = true;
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
        if (loading)
            return;
        loading = true;
        GameDiagnostics.Event("Menu", "Quit", this);
        StartCoroutine(QuitAfterTheClick());
    }

    private IEnumerator QuitAfterTheClick()
    {
        yield return new WaitForSecondsRealtime(ClickTime);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
#else
        Application.Quit();
#endif
    }
}
