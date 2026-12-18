using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The run keeper, in Level 01 (tag "PlayerPrefs"): when Level 01 opens fresh it starts the run's numbers again (times
/// and deaths) and stays through the levels (DontDestroyOnLoad); it goes away in the main menu.
/// (2026-12-17 #STRANDED-PREFS1) It called PlayerPrefs.DeleteAll() on EVERY load of Level 01, before checking whether it
/// was already there: a crash in Level 01 gave the death back and started the time again, and Unity's own saved values
/// (window size, full screen) were wiped. Now only the first one resets (StrandedRun.Reset), and only the run's keys; a
/// copy that finds one already there goes away at once. The main menu is noticed when it loads (it was asked every
/// frame); `instance` is never a destroyed copy (Restart and Main Menu threw errors after a crash in Level 01).
/// </summary>
public class DestroyPrefs : MonoBehaviour
{
    public static DestroyPrefs instance;
    [Tooltip("Not used (left from the old check).")]
    public GameObject[] other;
    [Tooltip("Not used (left from the old check).")]
    public bool alreadyThere = false;

    public void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);   // the run is already kept: a reload of Level 01 after a crash
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        StrandedRun.Reset("Level 01 opened fresh");
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this)
            instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (StrandedScenes.Is(scene, "Main Menu"))
            Destroy(gameObject);
    }

    public void RunDelete()
    {
        Destroy(gameObject);
    }
}
