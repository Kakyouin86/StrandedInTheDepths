using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// The music of Level 05 to Level 07 (tag "Music05"): it starts in the first of them and plays on through the next ones
/// (DontDestroyOnLoad); it goes away when Credits opens (the credits have their own) and in the main menu. It pauses with the pause menu.
/// (2026-12-17 #STRANDED-MUSIC1) A copy that finds the music already playing goes away BEFORE it becomes `instance`
/// (before: after a crash `instance` was the destroyed copy, and the pause menu's Main Menu threw an error); the scene
/// is checked when it loads, not every frame; with no pause menu in the scene it no longer throws an error.
/// </summary>
public class Music05 : MonoBehaviour
{
    private AudioSource _audioSource;
    public static Music05 instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);   // the music is already playing (a level loaded again)
            return;
        }
        instance = this;
        DontDestroyOnLoad(transform.gameObject);
        _audioSource = GetComponent<AudioSource>();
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
        // (2026-12-18 #STRANDED-MUSIC2) Any scene outside Level 05-07 (before: only the credits and the main menu, so a
        // cheat jump from Level 06 back to Level 02 played both tracks).
        if (!InRange(scene))
            Destroy(gameObject);
    }

    /// <summary>(#STRANDED-MUSIC2) Level 05 to Level 07: the levels this music plays in.</summary>
    static bool InRange(Scene scene)
    {
        return StrandedScenes.Is(scene, "Level 05") || StrandedScenes.Is(scene, "Level 06")
            || StrandedScenes.Is(scene, "Level 07");
    }

    public void PlayMusic()
    {
        if (_audioSource.isPlaying) return;
        _audioSource.Play();
    }

    public void StopMusic()
    {
        _audioSource.Stop();
    }

    public void Update()
    {
        if (UIPause.instance != null && UIPause.instance.isPaused)
            _audioSource.Pause();
        else
            _audioSource.UnPause();
    }

    public void RunDelete()
    {
        Destroy(gameObject);
    }
}
