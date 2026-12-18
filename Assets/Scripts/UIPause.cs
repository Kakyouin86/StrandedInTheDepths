using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The pause menu of the levels (Canvas prefab): Esc pauses and resumes (time stops); Resume, Restart Level and Main Menu
/// buttons.
/// (2026-12-17 #STRANDED-PAUSE1) Esc that closes the cheat panel no longer pauses too; Restart Level and Main Menu threw
/// errors (a missing or already destroyed run keeper or music object: after a crash in Level 01, or from Level 05 on);
/// pause, resume, restart and main menu go to the diagnostics log; the Main Menu name is read with or without its number.
/// </summary>
public class UIPause : MonoBehaviour
{
    public static UIPause instance;
    [Tooltip("Scene loaded by the Main Menu button (with or without its number).")]
    public string mainMenu;
    [Tooltip("The pause menu object, shown while the game is paused.")]
    public GameObject pauseScreen;
    [Tooltip("Read-out (Play): the game is paused.")]
    public bool isPaused;

    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        // (#STRANDED-PAUSE1) An Esc meant for the cheat panel (which closes it) is not a pause.
        if (Input.GetKeyDown(KeyCode.Escape) && !StrandedInTheDepthsCheatPanel.IsOpen)
            PauseUnpause();
    }

    public void PauseUnpause()
    {
        if (isPaused)
        {
            isPaused = false;
            pauseScreen.SetActive(false);
            Time.timeScale = 1.0f;
            GameDiagnostics.Event("Pause", "Resumed", this);
        }
        else
        {
            isPaused = true;
            pauseScreen.SetActive(true);
            Time.timeScale = 0.0f;
            GameDiagnostics.Event("Pause", "Paused in " + StrandedScenes.Current, this);
        }
    }

    public void RestartLevel()
    {
        GameDiagnostics.Event("Pause", "Restart " + StrandedScenes.Current, this);
        isPaused = false;
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        // As before: the run keeper goes, so a restart of Level 01 starts a new run (and does not in later levels).
        if (DestroyPrefs.instance != null)
            DestroyPrefs.instance.RunDelete();
    }

    public void MainMenu()
    {
        GameDiagnostics.Event("Pause", "Main Menu from " + StrandedScenes.Current, this);
        isPaused = false;
        pauseScreen.SetActive(false);
        Time.timeScale = 1.0f;
        StrandedScenes.Load(mainMenu);
        if (DestroyPrefs.instance != null)
            DestroyPrefs.instance.RunDelete();
        if (Music.instance != null)
            Music.instance.RunDelete();
        if (Music05.instance != null)
            Music05.instance.RunDelete();
    }
}
