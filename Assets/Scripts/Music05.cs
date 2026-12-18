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
        if (StrandedScenes.Is(scene, "Credits") || StrandedScenes.Is(scene, "Main Menu"))
            Destroy(gameObject);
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
