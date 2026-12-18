using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// Scene changes of a level, on the Player Rocket prefab: ReloadLevel after a crash, LoadNextLevel after the landing (the
/// next scene of File > Build Settings; after the last one, the first). CollisionHandler and the typed code I D K F A
/// call them with Invoke.
/// (2026-12-17 #STRANDED-SCENES1) One load only (the landing and the typed code together loaded twice); scene names read
/// without their number.
/// </summary>
public class SceneMan : MonoBehaviour
{
    public static SceneMan instance;
    [Tooltip("Not used by the game (left from an older level end).")]
    public string levelText;
    [Tooltip("Not used by the game: the next level is the next scene of File > Build Settings. Only the old EndLevel used it.")]
    public string levelToLoad;

    private bool loading;

    private void Awake()
    {
        instance = this;
    }

    public void EndLevel()
    {
        StartCoroutine(EndLevelCo());
    }

    public IEnumerator EndLevelCo()
    {
        UIController.instance.levelCompleteText.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        UIController.instance.FadeToBlack();
        yield return new WaitForSeconds((2.0f / UIController.instance.fadeSpeed) + 3f);
        // We will store information: PlayerPrefs. Unlocked is 1.
        PlayerPrefs.SetInt(StrandedScenes.Current + "_unlocked", 1);
        PlayerPrefs.SetString("CurrentLevel", StrandedScenes.Current);
        StrandedScenes.Load(levelToLoad);
    }

    public void ReloadLevel()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        if (loading) return;
        loading = true;
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex == SceneManager.sceneCountInBuildSettings ? 0 : nextSceneIndex);
    }
}
