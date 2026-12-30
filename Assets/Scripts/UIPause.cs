using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// The pause menu of the levels (Canvas prefab): Esc pauses and resumes (time stops); Resume, Restart Level and Main Menu
/// buttons.
/// (2026-12-17 #STRANDED-PAUSE1) Esc that closes the cheat panel no longer pauses too; Restart Level and Main Menu threw
/// errors (a missing or already destroyed run keeper or music object: after a crash in Level 01, or from Level 05 on);
/// pause, resume, restart and main menu go to the diagnostics log; the Main Menu name is read with or without its number.
/// (2026-12-24 #STRANDED-PAUSEDARK1) Esc in the first moments of a level stopped the fade from black half way, over the menu:
/// it was dark, or not seen at all. The menu is now drawn over the fade.
/// (2026-12-24 #RESUME-CD1) Resume and Esc count down first (Settings > Levels > Resume Countdown, 1 second): the level stays
/// stopped, so the hands are back on the keys when it goes on. Esc during the count opens the menu again. Restart Level and
/// Main Menu do not count.
/// (2026-12-24 #STRANDED-FLYKEYS1) The gamepad's Start button pauses and resumes too.
/// (2026-12-25 #TOUCH1) The pause button on the screen of a phone pauses (TouchRocket).
/// (2026-12-26 #AUTO-PAUSE1) In a browser, on a phone or tablet: a page that was hidden (a call, another app or tab, a locked
/// screen) comes back with the menu open. Settings > Touch > Pause When Hidden.
/// </summary>
public class UIPause : MonoBehaviour
{
    public static UIPause instance;
    [Tooltip("Scene loaded by the Main Menu button (with or without its number).")]
    public string mainMenu;
    [Tooltip("The pause menu object, shown while the game is paused.")]
    public GameObject pauseScreen;
    [Tooltip("(#RESUME-CD1) The text of the countdown, inside the pause menu. Off in the prefab. Its size, colour and place are "
        + "changed on that object. Empty = no countdown.")]
    public Text countdownText;
    [Tooltip("Read-out (Play): the game is paused (the countdown too).")]
    public bool isPaused;

    /// <summary>(2026-12-30 #RESUME-TOUCH1) The count after the pause runs: the finger buttons are already back.</summary>
    public bool IsCounting { get { return counting; } }
    private bool counting;     // Resume was pressed: the number is on the screen, the level still stopped
    private float countLeft;

    // (#STRANDED-FLYKEYS1) Start has another number on a Mac.
    // (2026-12-25 #WEB-START2) In a browser no number answered: the page is asked (Plugins/WebGL/GameGamepads.jslib).
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] private static extern int GameGamepadStart();
    private static bool startHeld;

    private static bool StartDown()
    {
        bool before = startHeld;
        startHeld = GameGamepadStart() != 0;
        return startHeld && !before;
    }
#else
#if UNITY_STANDALONE_OSX
    private const KeyCode StartButton = KeyCode.JoystickButton9;
#else
    private const KeyCode StartButton = KeyCode.JoystickButton7;
#endif

    private static bool StartDown() { return Input.GetKeyDown(StartButton); }
#endif

#if UNITY_WEBGL && !UNITY_EDITOR
    // (2026-12-26 #AUTO-PAUSE1) The page says if it was hidden since the last question (Plugins/WebGL/GamePageHidden.jslib). It is
    // asked at the very start of every frame, in every scene: before Unity counts the time (the first frame after a hide is worth
    // a third of a second, and the rocket flew on that long), and so that a hide in the menu does not pause the next level.
    [System.Runtime.InteropServices.DllImport("__Internal")] private static extern int GamePageWasHidden();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void WatchPage()
    {
        PlayerLoopSystem loop = PlayerLoop.GetCurrentPlayerLoop();
        var steps = new System.Collections.Generic.List<PlayerLoopSystem>(loop.subSystemList);
        steps.Insert(0, new PlayerLoopSystem { type = typeof(UIPause), updateDelegate = AskPage });
        loop.subSystemList = steps.ToArray();
        PlayerLoop.SetPlayerLoop(loop);
    }

    private static void AskPage()
    {
        if (GamePageWasHidden() == 0)
            return;
        TouchRocket.ForgetFingers();
        // In the count: the menu again, as Esc. With the menu open: nothing. The cheat panel does not stop it: the menu waits behind.
        if (instance == null || (instance.isPaused && !instance.counting)
            || !StrandedInTheDepthsSettings.PauseWhenHiddenOn || !TouchRocket.OnPhoneOrTablet)
            return;
        GameDiagnostics.Event("Pause", "The page was hidden", instance);
        instance.PauseUnpause();
    }
#endif

    /// <summary>(#AUTO-PAUSE1) A pause in the very frame of a level change left the next scene frozen, with no menu.</summary>
    private void OnDestroy()
    {
        if (isPaused)
            Time.timeScale = 1.0f;
    }

    private void Awake()
    {
        instance = this;
        StartDown();   // (2026-12-26 #WEB-START3) in a browser, a Start that skipped the story and is still held paused the level
        if (pauseScreen != null)
        {
            pauseScreen.transform.SetAsLastSibling();   // (#STRANDED-PAUSEDARK1)
            if (TouchRocket.OnPhoneOrTablet)
                AddMoveButton();
        }
    }

    // (2026-12-28 #TOUCH-SWAP1) On a phone or a tablet the pause has one more button, over Main Menu, a copy of it: it changes the
    // arrows for the stick and says which one is on. The four are closer together than the three.
    private const float MoveSpacing = 180f;   // 1920 x 1080
    private Text moveText;

    private void AddMoveButton()
    {
        var rows = new System.Collections.Generic.List<RectTransform>();
        foreach (Transform piece in pauseScreen.transform)
            if (piece.GetComponent<Button>() != null)
                rows.Add((RectTransform)piece);
        if (rows.Count == 0)
            return;
        RectTransform last = rows[rows.Count - 1];
        RectTransform move = Instantiate(last, last.parent);
        move.name = "Move Button";
        move.SetSiblingIndex(last.GetSiblingIndex());
        moveText = move.GetComponentInChildren<Text>(true);
        Button button = move.GetComponent<Button>();
        button.onClick = new Button.ButtonClickedEvent();   // not Main Menu's
        button.onClick.AddListener(() => { GameTouchStick.Swap(); ShowMove(); GameButtonPress.Blink(button); });   // (2026-12-29 #MENU-BLINK3) it blinks as the others
        rows.Insert(rows.Count - 1, move);
        for (int i = 0; i < rows.Count; i++)
            rows[i].anchoredPosition = new Vector2(0f, ((rows.Count - 1) * 0.5f - i) * MoveSpacing);
        ShowMove();
    }

    private void ShowMove()
    {
        if (moveText != null)
            moveText.text = GameTouchStick.Chosen ? "Move: Stick" : "Move: D-Pad";
    }

    void Update()
    {
        // (#STRANDED-PAUSE1) An Esc meant for the cheat panel (which closes it) is not a pause.
        bool start = StartDown();   // every frame, or a held Start would be missed or counted later
        if ((Input.GetKeyDown(KeyCode.Escape) || start || TouchRocket.PauseDown) && !StrandedInTheDepthsCheatPanel.BlocksGameInput)
        {
            MenuButtons.PauseSound(!isPaused || counting);
            PauseUnpause();
        }
        else if (counting && !StrandedInTheDepthsCheatPanel.BlocksGameInput)
        {
            // Never a jump after a long frame. The cheat panel, while open, holds the count.
            countLeft -= Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (countLeft <= 0f)
                GoOn();
            else
                ShowCount();
        }
    }

    /// <summary>Esc, Start and the Resume button: pause; from the pause, the countdown; from the countdown, the menu again.</summary>
    public void PauseUnpause()
    {
        if (counting)
        {
            counting = false;
            ShowMenu(true);
        }
        else if (isPaused)
        {
            countLeft = StrandedInTheDepthsSettings.ResumeCountdown;
            if (countLeft <= 0f || countdownText == null)
            {
                GoOn();
                return;
            }
            counting = true;
            ShowMenu(false);
            ShowCount();
        }
        else
        {
            ShowMenu(true);
            isPaused = true;
            pauseScreen.SetActive(true);
            Time.timeScale = 0.0f;
            GameDiagnostics.Event("Pause", "Paused in " + StrandedScenes.Current, this);
        }
    }

    private void GoOn()
    {
        counting = false;
        isPaused = false;
        pauseScreen.SetActive(false);
        Time.timeScale = 1.0f;
        GameDiagnostics.Event("Pause", "Resumed", this);
    }

    /// <summary>The menu's buttons, or the number of the countdown. The dark picture stays in both.</summary>
    private void ShowMenu(bool menu)
    {
        MenuButtons buttons = pauseScreen.GetComponent<MenuButtons>();
        if (buttons != null && !menu)
            buttons.enabled = false;
        foreach (Transform piece in pauseScreen.transform)
            piece.gameObject.SetActive(countdownText != null && piece == countdownText.transform ? !menu : menu);
        if (buttons != null && menu)
            buttons.enabled = true;
    }

    private void ShowCount()
    {
        int thousandths = Mathf.CeilToInt(countLeft * 1000f);
        countdownText.text = "Resuming\n" + thousandths / 1000 + "." + (thousandths % 1000).ToString("000");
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
