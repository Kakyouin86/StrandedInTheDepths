using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The rocket's collisions, and the Final Score table. On the Player Rocket prefab: touching the launch pad ("Friendly")
/// is fine, landing on the pad tagged "Finish" ends the level (its time is saved, the next scene loads), anything else is
/// a crash (one death more, the level loads again). In the Final Score scene the same component only fills the table:
/// the time of each level, the total time and the deaths.
/// (2026-12-17 #STRANDED-CRASH1) The Final Score is filled once when the scene opens (it read 20 saved values every frame,
/// and every level asked PlayerPrefs every frame whether it was the Final Score); with No crash on (cheat panel or the
/// typed code) the landing pad still finishes the level (before: nothing counted, the level could not be finished);
/// crash and landing stop the engine and its flames; times are written with a dot ("12.34") on every computer; crash,
/// landing and the level start go to the diagnostics log instead of plain Debug.Log lines.
/// (2026-12-18 #STRANDED-ESCAPE1) Leaving the level is a crash: out of everything the camera can ever show. The level's
/// CinemachineConfiner keeps the camera's centre inside its "World Boundaries" shape (a perspective camera: its screen
/// edges are not confined), so the camera shows that shape plus half a screen around it; the rocket past that (plus
/// Settings > Out Of Level Margin) can never be seen again = crash. Levels 06 and 07 have open sides near the landing
/// pad, and the rocket fell out of them for good.
/// </summary>
public class CollisionHandler : MonoBehaviour
{
    [Tooltip("Seconds between the crash or the landing and the next scene (the level again, or the next level).")]
    [SerializeField] float transitionLevelDelays = 2.0f;
    [Tooltip("Sound of the landing on the Finish pad.")]
    public AudioClip success;
    [Tooltip("Sound of a crash.")]
    public AudioClip crash;
    [Tooltip("Particles of the landing on the Finish pad.")]
    public ParticleSystem successParticles;
    [Tooltip("Particles of a crash.")]
    public ParticleSystem crashParticles;

    AudioSource audioSource;
    Collider2D levelEdge;   // (#STRANDED-ESCAPE1) the camera's limit, read from the level's CinemachineConfiner

    [Tooltip("Read-out (Play): the rocket crashed or landed and the next scene is coming; nothing else counts until then.")]
    public bool isTransitioning = false;

    public static CollisionHandler instance;

    [Header("Final Score scene only")]
    [Tooltip("Final Score: the run's total time (the time when Level 07 was finished).")]
    public Text totalTime;
    [Tooltip("Final Score: the time of each level. 08 to 10 are for levels the game does not have yet: leave them empty.")]
    public Text scoreLevel01, scoreLevel02, scoreLevel03, scoreLevel04, scoreLevel05, scoreLevel06, scoreLevel07, scoreLevel08, scoreLevel09, scoreLevel10;
    [Tooltip("Read-out (Play): the run time saved when each level was finished.")]
    public float oldScoreLevel01, oldScoreLevel02, oldScoreLevel03, oldScoreLevel04, oldScoreLevel05, oldScoreLevel06, oldScoreLevel07, oldScoreLevel08, oldScoreLevel09, oldScoreLevel10;
    [Tooltip("Read-out (Play): the time of each level alone (its saved run time minus the one before).")]
    public float actualScoreLevel02, actualScoreLevel03, actualScoreLevel04, actualScoreLevel05, actualScoreLevel06, actualScoreLevel07, actualScoreLevel08, actualScoreLevel09, actualScoreLevel10;
    [Tooltip("Final Score: the deaths of the run.")]
    public Text collisionsText;
    [Tooltip("Read-out (Play): the deaths of the run so far (saved on every scene change).")]
    public float collisions;
    [Tooltip("Read-out (Play): this scene's name without its number (\"Level 01\", \"Final Score\").")]
    public string sceneName;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        collisions = 0.0f;
        PlayerPrefLoadCrashes();
        sceneName = StrandedScenes.Current;
        if (sceneName == "Final Score")
            ShowFinalScore();
        else if (GetComponent<Movement>() != null)
        {
            var confiner = FindObjectOfType<Cinemachine.CinemachineConfiner>();
            levelEdge = confiner != null ? confiner.m_BoundingShape2D : null;
            if (levelEdge == null)
                GameDiagnostics.Event("Level", sceneName + ": no camera limit found, leaving the level is not checked", this);
            // (2026-12-26 #DIAG-RUNTIME1) The saved run time: the clock may not have read it yet, and the log said 0:00.00.
            GameDiagnostics.Event("Level", sceneName + " started (run time " + StrandedRun.FormatTime(PlayerPrefs.GetFloat(StrandedRun.TimeKey, 0f))
                + ", deaths " + collisions.ToString("0") + ")", this);
        }
    }

    /// <summary>(#STRANDED-ESCAPE1) Out of everything the camera can show, plus the margin = a crash (No crash does not
    /// cover it: the rocket would fall for good).</summary>
    void FixedUpdate()
    {
        if (levelEdge == null || isTransitioning || !StrandedInTheDepthsSettings.OutOfLevelCrashes)
            return;
        Vector2 at = transform.position;
        if (levelEdge.OverlapPoint(at))
            return;
        Vector2 nearest = levelEdge.ClosestPoint(at);   // the nearest place the camera's centre can reach
        Vector2 half = HalfView();
        float margin = StrandedInTheDepthsSettings.OutOfLevelMargin;
        if (Mathf.Abs(at.x - nearest.x) > half.x + margin || Mathf.Abs(at.y - nearest.y) > half.y + margin)
            StartCrashSequence("out of the level");
    }

    /// <summary>(#STRANDED-ESCAPE1) Half the width and height the camera shows at the rocket's depth.</summary>
    Vector2 HalfView()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return new Vector2(10f, 6f);
        float halfHeight = cam.orthographic ? cam.orthographicSize
            : Mathf.Abs(transform.position.z - cam.transform.position.z) * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        return new Vector2(halfHeight * cam.aspect, halfHeight);
    }

    /// <summary>(#STRANDED-CRASH1) The Final Score table, once: the same numbers the old per-frame code reached.</summary>
    void ShowFinalScore()
    {
        if (!PlayerPrefs.HasKey("Level 01"))
            return;   // as before: no finished level in this run, the table keeps what the scene shows
        oldScoreLevel01 = Saved("Level 01");
        oldScoreLevel02 = Saved("Level 02");
        oldScoreLevel03 = Saved("Level 03");
        oldScoreLevel04 = Saved("Level 04");
        oldScoreLevel05 = Saved("Level 05");
        oldScoreLevel06 = Saved("Level 06");
        oldScoreLevel07 = Saved("Level 07");
        actualScoreLevel02 = oldScoreLevel02 - oldScoreLevel01;
        actualScoreLevel03 = oldScoreLevel03 - oldScoreLevel02;
        actualScoreLevel04 = oldScoreLevel04 - oldScoreLevel03;
        actualScoreLevel05 = oldScoreLevel05 - oldScoreLevel04;
        actualScoreLevel06 = oldScoreLevel06 - oldScoreLevel05;
        actualScoreLevel07 = oldScoreLevel07 - oldScoreLevel06;

        // (2026-12-18 #STRANDED-SCORE1) A level skipped with a cheat has no saved time: "-" (before: a negative time).
        SetText(scoreLevel01, LevelSplit("Level 01", null));
        SetText(scoreLevel02, LevelSplit("Level 02", "Level 01"));
        SetText(scoreLevel03, LevelSplit("Level 03", "Level 02"));
        SetText(scoreLevel04, LevelSplit("Level 04", "Level 03"));
        SetText(scoreLevel05, LevelSplit("Level 05", "Level 04"));
        SetText(scoreLevel06, LevelSplit("Level 06", "Level 05"));
        SetText(scoreLevel07, LevelSplit("Level 07", "Level 06"));
        SetText(totalTime, StrandedRun.FormatSeconds(oldScoreLevel07) + " total time");
        float deaths = PlayerPrefs.GetFloat(StrandedRun.DeathsKey, 0f);   // (2026-12-18 #STRANDED-SCORE1) was the run time
        SetText(collisionsText, deaths.ToString("f0") + " deaths");
        GameDiagnostics.Event("Run", "Final Score: total " + StrandedRun.FormatSeconds(oldScoreLevel07) + " s, deaths " + deaths.ToString("f0"), this);
    }

    /// <summary>(#STRANDED-SCORE1) The time spent in one level: its saved run time minus the previous level's; "-" when
    /// either is missing (a level skipped with the cheat panel).</summary>
    static string LevelSplit(string key, string previousKey)
    {
        if (!PlayerPrefs.HasKey(key) || (previousKey != null && !PlayerPrefs.HasKey(previousKey)))
            return "-";
        float previous = previousKey != null ? PlayerPrefs.GetFloat(previousKey) : 0f;
        return StrandedRun.FormatSeconds(Mathf.Max(0f, PlayerPrefs.GetFloat(key) - previous));
    }

    /// <summary>A saved level time; a level with none gives the running time, as the old code did.</summary>
    float Saved(string key)
    {
        return PlayerPrefs.GetFloat(key, RunTime());
    }

    static float RunTime()
    {
        return Timer.instance != null ? Timer.instance.timeInLevel : 0f;
    }

    static void SetText(Text text, string value)
    {
        if (text != null) text.text = value;
    }

    void OnCollisionEnter(UnityEngine.Collision collision)
    {
        if (isTransitioning)
            return;

        switch (collision.gameObject.tag)
        {
            case "Friendly":   // the launch pad
            case "Fuel":
                break;
            case "Finish":
                StartFinishSequence();
                break;
            default:
                // (#STRANDED-CRASH1) No crash: only crashes are skipped; the Finish pad above still counts.
                if (StrandedInTheDepthsCheatPanel.NoCrash)
                    return;
                StartCrashSequence(collision.gameObject.name);
                break;
        }
    }

    public void StartCrashSequence()
    {
        StartCrashSequence("");
    }

    void StartCrashSequence(string hit)
    {
        isTransitioning = true;
        Movement movement = GetComponent<Movement>();
        if (movement != null)
        {
            movement.StopAll();
            movement.enabled = false;
        }
        audioSource.Stop();
        audioSource.PlayOneShot(crash);
        crashParticles.Play();
        StrandedVibration.Crash();   // (2026-12-25 #VIBRATE1)
        GetComponent<SceneMan>().Invoke("ReloadLevel", transitionLevelDelays);
        collisions++;
        GameDiagnostics.Event("Level", "Crash" + (hit.Length > 0 ? " on '" + hit + "'" : "") + " in " + sceneName
            + ": death " + collisions.ToString("0") + ", run time " + StrandedRun.FormatTime(RunTime()), this);
    }

    public void StartFinishSequence()
    {
        isTransitioning = true;
        if (Timer.instance != null)
            Timer.instance.stopTimer = true;

        // The run time when each level is finished, under the level's name (the Final Score reads Level 01 to Level 07).
        string level = StrandedScenes.Current;
        if (level.StartsWith("Level ") && Timer.instance != null)
            PlayerPrefs.SetFloat(level, Timer.instance.timeInLevel);

        Movement movement = GetComponent<Movement>();
        if (movement != null)
        {
            movement.StopAll();
            movement.enabled = false;
        }
        audioSource.Stop();
        audioSource.PlayOneShot(success);
        successParticles.Play();
        StrandedVibration.Landed();   // (2026-12-25 #VIBRATE1)
        if (UIController.instance != null && UIController.instance.levelCompleteText != null)
            UIController.instance.levelCompleteText.SetActive(true);
        GetComponent<SceneMan>().Invoke("LoadNextLevel", transitionLevelDelays);
        GameDiagnostics.Event("Level", level + " finished: run time " + StrandedRun.FormatTime(RunTime()) + ", deaths "
            + collisions.ToString("0"), this);
    }

    public void PlayerPrefLoadCrashes()
    {
        if (PlayerPrefs.HasKey(StrandedRun.DeathsKey)) collisions = PlayerPrefs.GetFloat(StrandedRun.DeathsKey);
    }

    public void OnDestroy()
    {
        PlayerPrefs.SetFloat(StrandedRun.DeathsKey, collisions);
    }
}
