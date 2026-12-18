using UnityEngine;

/// <summary>
/// The run's clock, on the HUD (Canvas prefab): it counts while a level is played and goes on from level to level (it is
/// saved on every scene change and read back when the next scene starts); it stops when the rocket lands on the Finish
/// pad. A new game starts it from 0 (StrandedRun.Reset).
/// (2026-12-17 #STRANDED-TIME1) Shown as m:ss.cc with a dot on every computer ("1:05.23"; before "1:5.23", and "1:5,23" on a
/// computer set to Spanish).
/// </summary>
public class Timer : MonoBehaviour
{
    [Tooltip("Read-out (Play): the run time in seconds, from the first level on.")]
    public float timeInLevel;
    [Tooltip("Read-out (Play): the clock is stopped (the rocket landed on the Finish pad).")]
    public bool stopTimer = false;
    public static Timer instance;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        timeInLevel = 0.0f;
        PlayerPrefLoad();
        stopTimer = false;
    }

    void Update()
    {
        if (!stopTimer)
        {
            timeInLevel += Time.deltaTime;
            if (UIController.instance != null && UIController.instance.timeInLevelText != null)
                UIController.instance.timeInLevelText.text = StrandedRun.FormatTime(timeInLevel);
        }
    }

    public void PlayerPrefLoad()
    {
        if (PlayerPrefs.HasKey(StrandedRun.TimeKey)) timeInLevel = PlayerPrefs.GetFloat(StrandedRun.TimeKey);
    }

    public void OnDestroy()
    {
        PlayerPrefs.SetFloat(StrandedRun.TimeKey, timeInLevel);
    }
}
