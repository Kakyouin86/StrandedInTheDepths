/*
 *  StrandedInTheDepthsCheatPanel.cs  (runtime, 2026-12-17 #STRANDED-CHEATS1, Docs/Revision-Stranded-2026-12-17.md)
 *
 *  Leo, 2026-12-17: "f2, settings, cheats! Eso tambien". The same panel and look as the other games' cheat panels:
 *  top-left, solid dark background, bold centered yellow titles, buttons share the row,
 *  ON switches green with white bold text, the hovered button's explanation by the mouse, the scene list in its own box
 *  to the right. What this game can use: next level, restart, finish the level, no crash, infinite fuel, refuel, reset
 *  the run, game speed, hide UI, go to scene.
 *
 *  The Cheat Panel Key (StrandedInTheDepthsSettings, F2 by default) opens / closes it in every build, release too.
 *  StrandedInTheDepthsSettings > Cheat Panel = Off turns it off for a build without cheats. Nothing to place in a scene:
 *  it spawns itself once (DontDestroyOnLoad) after the first scene loads. Esc or a click outside the panel also closes it
 *  (that Esc does not pause the game). While it is open the game goes on but gets no mouse or keys (2026-12-24
 *  #CHEAT-CLICK1, #CHEAT-INPUT1): a click on the panel does not reach the menu behind it, and Space, A and D do not fly the
 *  rocket. They come back when the click or key that closed the panel is let go (#CHEAT-CLOSE2).
 *
 *  Every button except Go to scene is also in Tools ▸ Stranded In The Depths Settings ("QA cheats (Play only)"): both
 *  call the shared Do / PickSpeed below. Every cheat is logged as [Cheats] and as a [Diag] EVENT [Cheats] line.
 *  The two typed codes of v2.0 (CheatJumpingLevels, CheatDisableCollisions) use the same No crash switch.
 */

using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;

public class StrandedInTheDepthsCheatPanel : MonoBehaviour
{
    private const float VirtualHeight = 720f;     // laid out for 720p, scaled to the screen
    private const float WindowWidth = 380f;
    private const float ButtonHeight = 30f;
    private const int HiddenDisplay = 7;          // overlay canvases moved here draw nowhere (same trick as Trailer Tools)
    private const float UiScanInterval = 0.5f;

    private static StrandedInTheDepthsCheatPanel instance;
    private static bool open;
    private static float speed = 1f;
    private static readonly float[] Speeds = { 0.25f, 0.5f, 1f, 2f, 3f, 4f, 5f, 6f };   // one row, as in the other panels
    private static bool hideUi;
    private static bool noCrash;
    private static bool infiniteFuel;

    // What the panel switched off, so closing it puts back only that.
    private static readonly List<BaseInputModule> mutedModules = new List<BaseInputModule>();
    // What Hide UI switched off: overlay canvases moved to a display nothing draws, camera canvases (the HUD) disabled.
    private static readonly Dictionary<Canvas, int> movedCanvases = new Dictionary<Canvas, int>();
    private static readonly List<Canvas> disabledCanvases = new List<Canvas>();

    private Rect window = new Rect(16f, 16f, WindowWidth, 10f);
    private bool showScenes, toggleScenes;
    // Not serialized: after a recompile in Play the copies came back without their textures (blank panel).
    [System.NonSerialized] private GUIStyle windowStyle, headerStyle, buttonStyle;
    [System.NonSerialized] private bool firstHeader;
    [System.NonSerialized] private Texture2D windowBackground;
    private string status = "";
    private string[] sceneNames;
    private float nextUiScan;

    /// <summary>The panel is open. The game asks BlocksGameInput, not this.</summary>
    public static bool IsOpen { get { return open; } }

    // (2026-12-24 #CHEAT-CLOSE2) The click or key that closes the panel is not for the game either. Unity can deliver that
    // click to OnGUI before the menus read the mouse, so nothing comes back until it is let go.
    private static bool returning;
    private static int closedFrame = -10;

    /// <summary>The panel is open, or the press that closed it is still down: the game reads no clicks or keys.</summary>
    public static bool BlocksGameInput { get { return open || returning; } }

    /// <summary>The key that opens / closes the panel (StrandedInTheDepthsSettings > Cheat Panel Key, F2 by default).</summary>
    public static KeyCode CheatKey { get { return StrandedInTheDepthsSettings.CheatPanelKey; } }

    /// <summary>The key's name for the panel's texts ("F2").</summary>
    public static string CheatKeyName { get { return CheatKey.ToString(); } }

    /// <summary>The cheat key went down this frame: never a game press (the logo's skip, "press any key").</summary>
    public static bool CheatKeyDownThisFrame { get { return Input.GetKeyDown(CheatKey); } }

    /// <summary>Cheat Panel is On in StrandedInTheDepthsSettings.</summary>
    public static bool Allowed { get { return StrandedInTheDepthsSettings.CheatPanelOn; } }

    /// <summary>"No crash": hitting anything but the landing pad does nothing (CollisionHandler reads it). Set by the panel
    /// or by the typed code I D D Q D, also while the panel is Off. This Play only.</summary>
    public static bool NoCrash { get { return noCrash; } }

    /// <summary>"Infinite fuel": the rocket burns no fuel (FuelSystem reads it).</summary>
    public static bool InfiniteFuel { get { return instance != null && infiniteFuel; } }

    /// <summary>No crash on / off, from the panel or the typed code; logged either way.</summary>
    public static void ToggleNoCrash(string from)
    {
        noCrash = !noCrash;
        string message = (noCrash ? "No crash On: hitting a wall or an obstacle does nothing; the landing pad still finishes the level. This Play only."
                                  : "No crash off: hitting anything but a pad crashes again.") + " (" + from + ")";
        if (instance != null)
            instance.status = message;
        Log(message);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
        open = false;
        speed = 1f;
        hideUi = false;
        noCrash = false;
        infiniteFuel = false;
        returning = false;
        closedFrame = -10;
        mutedModules.Clear();
        movedCanvases.Clear();
        disabledCanvases.Clear();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        if (instance != null || !Allowed)
            return;
        GameObject go = new GameObject("Stranded In The Depths Cheat Panel");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<StrandedInTheDepthsCheatPanel>();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SetOpen(false);
            ReturnGameInput(true);
            SetHideUi(false);
            if (speed != 1f) SetSpeed(1f);
            instance = null;
        }
        if (windowBackground != null)
            Destroy(windowBackground);
        if (_hintBackground != null)
            Destroy(_hintBackground);
        for (int i = 0; i < _onTextures.Count; i++)
            if (_onTextures[i] != null)
                Destroy(_onTextures[i]);
    }

    private void Update()
    {
        if (!Allowed)
        {
            // Cheat Panel turned Off during Play: everything back to normal.
            if (open) SetOpen(false);
            ReturnGameInput(false);
            if (speed != 1f) SetSpeed(1f);
            if (hideUi) SetHideUi(false);
            noCrash = false;
            infiniteFuel = false;
            return;
        }

        KeepSpeed();

        if (Input.GetKeyDown(CheatKey))
            SetOpen(!open);

        if (BlocksGameInput)
            MuteInputModules();   // a scene change brings a new EventSystem
        ReturnGameInput(false);

        if (hideUi && Time.unscaledTime >= nextUiScan)
        {
            nextUiScan = Time.unscaledTime + UiScanInterval;
            HideCanvases();       // a scene change brings new canvases
        }
    }

    private void LateUpdate()
    {
        GameOpenPanel.Keep(ref _drawer, this, open, _draw ?? (_draw = DrawPanel));
        // The panel needs the pointer.
        if (open)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    private void SetOpen(bool value)
    {
        bool wasOpen = open;
        open = value;
        if (value)
        {
            status = "";
            returning = false;
            MuteInputModules();
            Log("Panel open (" + CheatKeyName + ").");
        }
        else if (wasOpen)
        {
            returning = true;   // ReturnGameInput ends it
            closedFrame = Time.frameCount;
            Log("Panel closed (game input back).");
        }
    }

    /// <summary>(2026-12-24 #CHEAT-CLOSE2) The game and the menus listen again once the click or key that closed the panel is
    /// up. <paramref name="now"/> = without waiting (the panel is going away).</summary>
    private static void ReturnGameInput(bool now)
    {
        if (!returning)
            return;
        if (!now && (Time.frameCount - closedFrame <= 1
            || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2)
            || Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2)
            || Input.GetKey(KeyCode.Escape) || Input.GetKey(CheatKey)))
            return;
        returning = false;
        RestoreInputModules();
    }

    // (2026-12-24 #CHEAT-CLICK1) Switching the module off was not enough: the EventSystem keeps its current module and goes
    // on using it. It now reads from a mouse and keys that do nothing.
    private sealed class NoInput : BaseInput
    {
        public override bool mousePresent { get { return false; } }
        public override bool GetMouseButtonDown(int button) { return false; }
        public override bool GetMouseButtonUp(int button) { return false; }
        public override bool GetMouseButton(int button) { return false; }
        public override Vector2 mouseScrollDelta { get { return Vector2.zero; } }
        public override int touchCount { get { return 0; } }
        public override float GetAxisRaw(string axisName) { return 0f; }
        public override bool GetButtonDown(string buttonName) { return false; }
    }

    private static void MuteInputModules()
    {
        EventSystem es = EventSystem.current;
        if (es == null)
            return;
        BaseInputModule module = es.GetComponent<BaseInputModule>();
        if (module == null || module.inputOverride is NoInput)
            return;
        NoInput none = es.GetComponent<NoInput>();
        module.inputOverride = none != null ? none : es.gameObject.AddComponent<NoInput>();
        if (!mutedModules.Contains(module))
            mutedModules.Add(module);
    }

    private static void RestoreInputModules()
    {
        for (int i = 0; i < mutedModules.Count; i++)
            if (mutedModules[i] != null)
                mutedModules[i].inputOverride = null;
        mutedModules.Clear();
    }

    // ── GUI ─────────────────────────────────────────────────────────────────────────────

    private GUIStyle WindowStyle()
    {
        if (windowStyle != null)
            return windowStyle;
        windowBackground = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
        windowBackground.SetPixel(0, 0, new Color(0.08f, 0.08f, 0.1f, 1f));
        windowBackground.Apply();
        windowStyle = new GUIStyle(GUI.skin.window);
        windowStyle.normal.background = windowBackground;
        windowStyle.onNormal.background = windowBackground;
        // The skin's high-DPI copies win over .background; without this the see-through texture still drew.
#if UNITY_EDITOR
        // scaledBackgrounds exists only in the Editor (the high-DPI copies of the Editor skin), not in a player build.
        windowStyle.normal.scaledBackgrounds = new Texture2D[0];
        windowStyle.onNormal.scaledBackgrounds = new Texture2D[0];
#endif
        windowStyle.border = new RectOffset(0, 0, 0, 0);
        windowStyle.normal.textColor = Color.white;
        windowStyle.onNormal.textColor = Color.white;
        return windowStyle;
    }

    // The boxes drawn in the last Repaint (the panel, the scene list), in the panel area's coordinates: a mouse press
    // outside all of them, or Esc, closes the panel.
    readonly List<Rect> _panelRects = new List<Rect>();

    string CloseRequest()
    {
        Event e = Event.current;
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
        {
            e.Use();
            return "Esc";
        }
        if (e.type == EventType.MouseDown && _panelRects.Count > 0)
        {
            Vector2 mouse = e.mousePosition - window.position;   // the boxes were measured inside the panel's area
            for (int i = 0; i < _panelRects.Count; i++)
                if (_panelRects[i].Contains(mouse))
                    return null;
            e.Use();
            return "a click outside the panel";
        }
        return null;
    }

    void CloseFromOutside(string how)
    {
        SetOpen(false);
        Debug.Log("[Cheats] Panel closed with " + how + ".");
    }

    // (2026-12-28 #GUI-OPEN1) Drawn by a component that is on only while the panel is open: closed, it costs nothing.
    private GameOpenPanel _drawer;
    private System.Action _draw;   // kept: made again on every frame, it was garbage

    private void DrawPanel()
    {
        if (!open)
            return;

        float scale = Mathf.Max(0.5f, Screen.height / VirtualHeight);   // always the same size on screen
        Matrix4x4 prev = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        GUI.depth = -1002;   // on top of any other OnGUI
        Color prevColor = GUI.color, prevContent = GUI.contentColor, prevBackground = GUI.backgroundColor;
        GUI.color = Color.white;
        GUI.contentColor = Color.white;
        GUI.backgroundColor = Color.white;
        if (Event.current.type == EventType.Repaint)
            _panelRects.Clear(); // DrawPanelBox fills it again

        // The scene list opens and closes between frames, never inside one window's events.
        if (toggleScenes && Event.current.type == EventType.Layout)
        {
            toggleScenes = false;
            showScenes = !showScenes;
        }

        GUILayout.BeginArea(new Rect(window.x, window.y, WindowWidth * 2f + 8f, VirtualHeight - window.y));
        GUILayout.BeginHorizontal();
        DrawPanelBox(string.Format("Cheats  ({0} / Esc / click outside)", CheatKeyName), DrawWindow);
        if (showScenes)
        {
            GUILayout.Space(8f);
            DrawPanelBox("Go to scene", DrawScenesWindow);
        }
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
        // After the boxes: their buttons take their own clicks first. (2026-12-26 #CHEAT-CLOSE3) And after the area: inside it Unity
        // hides the clicks that fall beyond its edge, so on the right part of the screen a click did not close the panel.
        string closeBy = CloseRequest();
        DrawHintBox(scale); // the hovered button's explanation, by the mouse
        GUI.matrix = prev;
        GUI.color = prevColor;
        GUI.contentColor = prevContent;
        GUI.backgroundColor = prevBackground;
        if (closeBy != null)
            CloseFromOutside(closeBy);
    }

    // One panel box: the window look (dark background, no frame) with its title on top.
    [System.NonSerialized] GUIStyle _boxStyle;
    [System.NonSerialized] GUIStyle _titleStyle;

    private void DrawPanelBox(string title, System.Action body)
    {
        if (_boxStyle == null)
        {
            GUIStyle w = WindowStyle();
            _boxStyle = new GUIStyle(w) { padding = new RectOffset(w.padding.left, w.padding.right, 6, w.padding.bottom) };
            _boxStyle.normal.textColor = Color.white;
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                font = w.font,
                fontSize = w.fontSize,
                fontStyle = w.fontStyle,
            };
            _titleStyle.normal.textColor = Color.white;
        }
        // As tall as its content: the spare height of the panel area goes to a FlexibleSpace under the box.
        GUILayout.BeginVertical(GUILayout.Width(BoxWidth(title)));
        bool scroll = BeginBoxScroll(title); // a bar only when the box is taller than the screen
        GUILayout.BeginVertical(_boxStyle, GUILayout.Width(WindowWidth));
        GUILayout.Label(title, _titleStyle);
        firstHeader = true;   // no extra space between the title and the first section
        body();
        GUILayout.EndVertical();
        EndBoxScroll(title, scroll);
        if (Event.current.type == EventType.Repaint)
            _panelRects.Add(GUILayoutUtility.GetLastRect()); // the box, for "click outside"
        GUILayout.FlexibleSpace();
        GUILayout.EndVertical();
    }

    // A box that is taller than the screen (a small Game view) gets a vertical scroll bar; a box that fits has none.
    const float ScrollBarRoom = 18f;
    readonly Dictionary<string, float> _boxHeights = new Dictionary<string, float>();
    readonly Dictionary<string, bool> _boxScrolls = new Dictionary<string, bool>();
    readonly Dictionary<string, Vector2> _boxScrollPositions = new Dictionary<string, Vector2>();

    /// <summary>The height there is for a box, from its top to the bottom of the screen.</summary>
    float BoxRoomHeight()
    {
        float scale = Mathf.Max(0.5f, Screen.height / VirtualHeight);
        return Mathf.Max(80f, Mathf.Min(Screen.height / scale, VirtualHeight) - window.y - 4f);
    }

    /// <summary>The box's width: wider by the bar when its last measured height does not fit. Decided on the Layout
    /// pass, so every event of one frame sees the same layout.</summary>
    float BoxWidth(string key)
    {
        if (Event.current.type == EventType.Layout)
        {
            float measured;
            _boxHeights.TryGetValue(key, out measured);
            _boxScrolls[key] = measured > BoxRoomHeight() + 0.5f;
        }
        bool scroll;
        _boxScrolls.TryGetValue(key, out scroll);
        return scroll ? WindowWidth + ScrollBarRoom : WindowWidth;
    }

    bool BeginBoxScroll(string key)
    {
        bool scroll;
        _boxScrolls.TryGetValue(key, out scroll);
        if (!scroll)
            return false;
        Vector2 position;
        _boxScrollPositions.TryGetValue(key, out position);
        _boxScrollPositions[key] = GUILayout.BeginScrollView(position, false, false, GUIStyle.none, GUI.skin.verticalScrollbar,
            GUIStyle.none, GUILayout.Width(WindowWidth + ScrollBarRoom), GUILayout.Height(BoxRoomHeight()));
        return true;
    }

    void EndBoxScroll(string key, bool scroll)
    {
        if (Event.current.type == EventType.Repaint)
            _boxHeights[key] = GUILayoutUtility.GetLastRect().height;
        if (scroll)
            GUILayout.EndScrollView();
    }

    private void DrawWindow()
    {
        float inner = WindowWidth - WindowStyle().padding.horizontal - 8f;
        GUILayout.BeginVertical(GUILayout.Width(inner));

        // Every button below calls the shared Do / PickSpeed (end of this file), the same calls as the "QA cheats" rows
        // of Tools ▸ Stranded In The Depths Settings. Labels come from Label().
        Header("Level");
        GUILayout.BeginHorizontal();
        Plain(Cheat.NextLevel);
        Plain(Cheat.RestartLevel);
        Plain(Cheat.FinishLevel);
        GUILayout.EndHorizontal();

        Header("Rocket");
        GUILayout.BeginHorizontal();
        Toggle(Cheat.NoCrash);
        Toggle(Cheat.InfiniteFuel);
        Plain(Cheat.Refuel);
        GUILayout.EndHorizontal();

        Header("Run");
        Plain(Cheat.ResetRun);

        Header("Speed");
        GUILayout.BeginHorizontal();
        _narrowButtons = true;   // eight buttons: 2 px side padding keeps "x0.25" on one line
        Color prevBg = GUI.backgroundColor;
        _rowTip = SpeedTip;
        for (int i = 0; i < Speeds.Length; i++)
        {
            float s = Speeds[i];
            GUI.backgroundColor = Mathf.Approximately(speed, s) ? Selected : prevBg;   // as in the other games
            if (Button(SpeedLabel(s), Mathf.Approximately(speed, s)))
                PickSpeed(s);
        }
        GUI.backgroundColor = prevBg;
        _narrowButtons = false;
        _rowTip = null;
        GUILayout.EndHorizontal();

        Header("Screen");
        Color prevUiBg = GUI.backgroundColor;
        bool uiHidden = IsOn(Cheat.HideUi);
        GUI.backgroundColor = uiHidden ? Selected : prevUiBg;   // as in the other games
        _nextTip = Explain(Cheat.HideUi);
        if (Button(Label(Cheat.HideUi), uiHidden))
            Do(Cheat.HideUi);
        GUI.backgroundColor = prevUiBg;

        Header("Go to scene");
        _nextTip = ListTip;
        if (Button(showScenes ? "Hide the list" : "Show the list  (opens on the right)"))
            toggleScenes = true;

        // Zero height while there is no message (same control count either way).
        bool noStatus = string.IsNullOrEmpty(status);
        GUILayout.Space(noStatus ? 0f : 4f);
        if (noStatus)
            GUILayout.Label(GUIContent.none, EmptyStatusStyle(), GUILayout.Height(0f));
        else
            // Wrapped and as wide as the panel: a long message must not widen the panel after a click.
            GUILayout.Label(status, StatusStyle(), GUILayout.Width(inner));

        GUILayout.EndVertical();
    }

    /// <summary>A button that does one thing.</summary>
    void Plain(Cheat cheat)
    {
        _nextTip = Explain(cheat);
        GUI.enabled = CanDo(cheat);
        if (Button(Label(cheat)))
            Do(cheat);
        GUI.enabled = true;
    }

    /// <summary>A switch: green while it is ON.</summary>
    void Toggle(Cheat cheat)
    {
        _nextTip = Explain(cheat);
        if (Button(Label(cheat), IsOn(cheat)))
            Do(cheat);
    }

    // ── shared with Tools ▸ Stranded In The Depths Settings ────────────────────────────────────────────────────────
    // The settings Inspector (StrandedInTheDepthsSettingsEditor) draws every button of this panel except Go to scene, as its
    // "QA cheats (Play only)" rows. Both call these, so a cheat does, says and logs exactly the same from either place.

    public enum Cheat
    {
        NextLevel, RestartLevel, FinishLevel,   // Level
        NoCrash, InfiniteFuel, Refuel,          // Rocket
        ResetRun,                               // Run
        HideUi,                                 // Screen
    }

    /// <summary>The panel exists (Play) and Cheat Panel is On in the settings: the cheats can run.</summary>
    public static bool Ready { get { return instance != null && Allowed; } }

    /// <summary>The last cheat message (the panel's status line).</summary>
    public static string LastStatus { get { return instance != null ? instance.status : ""; } }

    public static float CurrentSpeed { get { return speed; } }

    public static float[] SpeedChoices { get { return (float[])Speeds.Clone(); } }

    /// <summary>"x0.25", "x1": the label of a Speed button.</summary>
    public static string SpeedLabel(float value)
    {
        return "x" + value.ToString("0.##", CultureInfo.InvariantCulture);
    }

    /// <summary>The button text, as the panel shows it now (a switch says its state).</summary>
    public static string Label(Cheat cheat)
    {
        switch (cheat)
        {
            case Cheat.NextLevel: return "Next level";
            case Cheat.RestartLevel: return "Restart";
            case Cheat.FinishLevel: return "Finish level";
            case Cheat.NoCrash: return IsOn(cheat) ? "No crash: On" : "No crash: Off";
            case Cheat.InfiniteFuel: return IsOn(cheat) ? "Infinite fuel: On" : "Infinite fuel: Off";
            case Cheat.Refuel: return "Refuel";
            case Cheat.ResetRun: return "Reset run (times and deaths)";
            case Cheat.HideUi: return IsOn(cheat) ? "UI: hidden" : "UI: shown";
            default: return cheat.ToString();
        }
    }

    /// <summary>A switch is ON (green).</summary>
    public static bool IsOn(Cheat cheat)
    {
        if (cheat == Cheat.NoCrash)
            return noCrash;   // the typed code sets it too, with or without the panel
        if (instance == null)
            return false;
        switch (cheat)
        {
            case Cheat.InfiniteFuel: return infiniteFuel;
            case Cheat.HideUi: return hideUi;
            default: return false;
        }
    }

    /// <summary>(2026-12-26 #CHEAT-GREY1) Without a rocket there is nothing to finish or fill: those two are grey.</summary>
    public static bool CanDo(Cheat cheat)
    {
        return Ready && ((cheat != Cheat.FinishLevel && cheat != Cheat.Refuel) || LevelRocket() != null);
    }

    public static void Do(Cheat cheat)
    {
        StrandedInTheDepthsCheatPanel p = instance;
        if (p == null || !CanDo(cheat))
            return;
        UnityEngine.SceneManagement.Scene scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        CollisionHandler rocket = LevelRocket();
        switch (cheat)
        {
            case Cheat.NextLevel:
            {
                int count = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
                int next = scene.buildIndex + 1 < count ? scene.buildIndex + 1 : 0;   // as the game does after the last scene
                p.GoToScene(next, SceneName(next));
                p.Say("Next level: {0} (this level's time is not saved).", SceneName(next));
                break;
            }
            case Cheat.RestartLevel:
                p.GoToScene(scene.buildIndex, scene.name);
                p.Say("Restart: {0} again (the run time and the deaths go on).", scene.name);
                break;
            case Cheat.FinishLevel:
                if (rocket == null) { p.Say("No level here (no rocket in this scene)."); break; }
                if (rocket.isTransitioning) { p.Say("The rocket already crashed or landed: wait for the next scene."); break; }
                rocket.StartFinishSequence();
                p.Say("Level finished as if the rocket landed: its time is saved, the next scene loads in 2 seconds.");
                break;
            case Cheat.NoCrash:
                ToggleNoCrash("cheat panel");
                break;
            case Cheat.InfiniteFuel:
                infiniteFuel = !infiniteFuel;
                p.Say(infiniteFuel ? "Infinite fuel On: the rocket burns nothing. This Play only (Refuel fills an empty tank)."
                                   : "Infinite fuel off: the rocket burns fuel again.");
                break;
            case Cheat.Refuel:
            {
                FuelSystem fuel = FindObjectOfType<FuelSystem>();
                if (fuel == null) { p.Say("No rocket in this scene."); break; }
                fuel.Refuel();
                p.Say("Tank full: {0}%.", fuel.maxFuel.ToString("0"));
                break;
            }
            case Cheat.ResetRun:
                StrandedRun.Reset("cheat panel");
                if (Timer.instance != null) Timer.instance.timeInLevel = 0f;
                if (rocket != null) rocket.collisions = 0f;
                p.Say("Run reset: the level times, the run time and the deaths start again from 0.");
                break;
            case Cheat.HideUi:
                p.SetHideUi(!hideUi);
                p.Say(hideUi ? "UI hidden. Close the panel with {0} for a clean shot." : "UI back.", CheatKeyName);
                break;
        }
    }

    /// <summary>The rocket of the level being played (the Collision Handler on it); null in the menus.</summary>
    static CollisionHandler LevelRocket()
    {
        CollisionHandler h = CollisionHandler.instance;
        return h != null && h.GetComponent<Movement>() != null ? h : null;
    }

    /// <summary>The file name of a build scene ("03 - Level 01").</summary>
    static string SceneName(int buildIndex)
    {
        return System.IO.Path.GetFileNameWithoutExtension(
            UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(buildIndex));
    }

    /// <summary>Speed row: game speed (Time.timeScale).</summary>
    public static void PickSpeed(float value)
    {
        StrandedInTheDepthsCheatPanel p = instance;
        if (p == null || !Ready)
            return;
        SetSpeed(value);
        p.Say("Game speed {0}.", SpeedLabel(value));
    }

    private void DrawScenesWindow()
    {
        float inner = WindowWidth - WindowStyle().padding.horizontal - 8f;
        GUILayout.BeginVertical(GUILayout.Width(inner));
        string[] names = SceneNames();
        _rowTip = SceneTip;
        for (int i = 0; i < names.Length; i += 2)
        {
            GUILayout.BeginHorizontal();
            for (int j = i; j < i + 2 && j < names.Length; j++)
            {
                if (Button(names[j]))
                    GoToScene(j, names[j]);
            }
            GUILayout.EndHorizontal();
        }
        _rowTip = null;
        GUILayout.EndVertical();
    }

    // ── What a button does, in a small box next to the mouse ─────────────────────────────────────────────────────
    // Every button carries its explanation as a GUIContent tooltip. After the panel's boxes, OnGUI reads the hovered one
    // (GUI.tooltip, Repaint only) and draws it in a box by the mouse, outside the layout: the panel keeps its size.
    [System.NonSerialized] string _nextTip;   // the next Button's explanation (that Button takes it)
    [System.NonSerialized] string _rowTip;    // every Button of a row (speeds, the scene list) until cleared
    [System.NonSerialized] GUIStyle _hintStyle;
    [System.NonSerialized] Texture2D _hintBackground;

    string TakeTip()
    {
        string t = _nextTip ?? _rowTip ?? "";
        _nextTip = null;
        return t;
    }

    void DrawHintBox(float scale)
    {
        if (Event.current.type != EventType.Repaint)
            return;
        string tip = GUI.tooltip;
        if (string.IsNullOrEmpty(tip))
            return;
        if (_hintStyle == null)
        {
            _hintBackground = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            _hintBackground.SetPixel(0, 0, new Color(0.17f, 0.18f, 0.23f, 0.97f));
            _hintBackground.Apply();
            _hintStyle = new GUIStyle(GUI.skin.label)
            {
                wordWrap = true,
                fontSize = 12,
                alignment = TextAnchor.UpperLeft,
                padding = new RectOffset(8, 8, 6, 6),
                margin = new RectOffset(0, 0, 0, 0),
            };
            _hintStyle.normal.background = _hintBackground;
            _hintStyle.normal.textColor = new Color(1f, 0.93f, 0.62f); // soft yellow, like the section headers
        }
        const float width = 260f;
        float height = _hintStyle.CalcHeight(new GUIContent(tip), width);
        float screenW = Screen.width / scale, screenH = Screen.height / scale;
        Vector2 mouse = Event.current.mousePosition;
        float x = Mathf.Clamp(mouse.x + 16f, 4f, Mathf.Max(4f, screenW - width - 4f));
        float y = mouse.y + 20f;
        if (y + height > screenH - 4f)
            y = Mathf.Max(4f, mouse.y - height - 8f);
        GUI.Label(new Rect(x, y, width, height), tip, _hintStyle);
    }

    private const string SpeedTip = "Game speed: x1 = normal, lower = slow motion, higher = fast forward.";
    private const string ListTip = "Opens or closes the list of scenes on the right; a click on a scene loads it.";
    private const string SceneTip = "Loads this scene now.";

    /// <summary>What a cheat does, in one or two short lines (the panel's hover box and the Settings tooltips).</summary>
    public static string Explain(Cheat cheat)
    {
        switch (cheat)
        {
            case Cheat.NextLevel: return "Loads the next scene of the build now (after Level 07: the credits). This level's time is not saved.";
            case Cheat.RestartLevel: return "Loads this scene again. The run time and the deaths go on, as after a crash.";
            case Cheat.FinishLevel: return "Finishes the level as if the rocket landed on the pad: its time is saved and the next scene loads. Levels only.";
            case Cheat.NoCrash: return "On: walls and obstacles do nothing; the landing pad still finishes the level. The typed code I D D Q D does the same. This Play only.";
            case Cheat.InfiniteFuel: return "On: the rocket burns no fuel. This Play only.";
            case Cheat.Refuel: return "Fills the tank now, as the launch pad does (an empty rocket flies again).";
            case Cheat.ResetRun: return "Level times, run time and deaths back to 0, as a new game does. The Final Score shows only what comes after.";
            case Cheat.HideUi: return "Hides the HUD (level, time, fuel) and every menu for clean shots. Click again to show them.";
        }
        return "";
    }

    [System.NonSerialized] GUIStyle _statusStyle;

    GUIStyle StatusStyle()
    {
        if (_statusStyle == null)
            _statusStyle = new GUIStyle(GUI.skin.label) { wordWrap = true };
        return _statusStyle;
    }

    // The blank status line has the status label's side margins: GUILayout lines a column up on the smallest side
    // margin among its rows, so a margin-less blank row made every button grow after the first click.
    [System.NonSerialized] GUIStyle _emptyStatusStyle;

    GUIStyle EmptyStatusStyle()
    {
        if (_emptyStatusStyle == null)
        {
            RectOffset m = StatusStyle().margin;
            _emptyStatusStyle = new GUIStyle(GUIStyle.none) { margin = new RectOffset(m.left, m.right, 0, 0) };
        }
        return _emptyStatusStyle;
    }

    // A switch that is ON is the same button, recoloured bright green, with white bold text (same in every game).
    [System.NonSerialized] GUIStyle _onStyle;
    [System.NonSerialized] readonly List<Texture2D> _onTextures = new List<Texture2D>();
    static readonly Color OnGreen = new Color(0.22f, 0.72f, 0.32f, 1f);
    // The tint of the chosen speed and of "UI: HIDDEN": the same teal as the other games' panels.
    static readonly Color Selected = new Color(0.3f, 0.75f, 0.8f);

    // Every button has min 0 and the same max, so GUILayout splits a row into equal parts whatever the text says.
    private const float EqualSplit = 10000f;

    private bool Button(string label, bool on)
    {
        if (!on)
            return Button(label);
        if (_onStyle == null)
        {
            // The skin's own button picture recoloured green (a tint cannot brighten the dark grey skin button).
            GUIStyle skin = GUI.skin.button;
            _onStyle = new GUIStyle(skin)
            {
                fontSize = 12,
                clipping = TextClipping.Clip,
                fontStyle = FontStyle.Bold,
            };
            FitButton(_onStyle);
            SetGreen(_onStyle.normal, skin.normal);
            SetGreen(_onStyle.hover, skin.hover);
            SetGreen(_onStyle.active, skin.active);
            SetGreen(_onStyle.focused, skin.normal);
        }
        Color was = GUI.backgroundColor;
        GUI.backgroundColor = Color.white;   // a tint would darken the green
        bool clicked = GUILayout.Button(new GUIContent(label, TakeTip()), Narrowed(_onStyle), GUILayout.MinWidth(0f), GUILayout.MaxWidth(EqualSplit));
        GUI.backgroundColor = was;
        return clicked;
    }

    void SetGreen(GUIStyleState to, GUIStyleState from)
    {
        to.background = Green(from.background);
#if UNITY_EDITOR // Editor-only property, see the window style
        Texture2D[] scaled = from.scaledBackgrounds;
        var greens = new Texture2D[scaled != null ? scaled.Length : 0];
        for (int i = 0; i < greens.Length; i++)
            greens[i] = Green(scaled[i]);
        to.scaledBackgrounds = greens;
#endif
        to.textColor = Color.white;
    }

    /// <summary>A green copy of a skin texture: same alpha (shape), brightness mapped onto OnGreen.</summary>
    Texture2D Green(Texture2D src)
    {
        if (src == null)
            return null;
        RenderTexture rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32);
        RenderTexture prev = RenderTexture.active;
        Graphics.Blit(src, rt);
        RenderTexture.active = rt;
        var tex = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = src.filterMode,
            wrapMode = TextureWrapMode.Clamp,
        };
        tex.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        Color[] px = tex.GetPixels();
        float max = 0.0001f;
        for (int i = 0; i < px.Length; i++)
            if (px[i].a > 0.5f && px[i].grayscale > max)
                max = px[i].grayscale;
        for (int i = 0; i < px.Length; i++)
        {
            float k = Mathf.Clamp01(px[i].grayscale / max);   // keeps the bevel: lighter edge, darker body
            px[i] = new Color(OnGreen.r * (0.55f + 0.45f * k), OnGreen.g * (0.55f + 0.45f * k),
                OnGreen.b * (0.55f + 0.45f * k), px[i].a);
        }
        tex.SetPixels(px);
        tex.Apply();
        _onTextures.Add(tex);
        return tex;
    }

    // The speed row has eight buttons: they use 2 px side padding so "x0.25" stays on one line.
    [System.NonSerialized] bool _narrowButtons;
    [System.NonSerialized] readonly Dictionary<GUIStyle, GUIStyle> _narrowStyles = new Dictionary<GUIStyle, GUIStyle>();
    GUIStyle Narrowed(GUIStyle s)
    {
        if (!_narrowButtons) return s;
        GUIStyle n;
        if (!_narrowStyles.TryGetValue(s, out n))
        {
            n = new GUIStyle(s) { padding = new RectOffset(2, 2, s.padding.top, s.padding.bottom) };
            _narrowStyles[s] = n;
        }
        return n;
    }

    private bool Button(string label)
    {
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 12, clipping = TextClipping.Clip };
            FitButton(buttonStyle);
        }
        // Min 0 / max EqualSplit: the buttons of a row get equal parts; a long label wraps onto a second line.
        return GUILayout.Button(new GUIContent(label, TakeTip()), Narrowed(buttonStyle), GUILayout.MinWidth(0f), GUILayout.MaxWidth(EqualSplit));
    }

    // A label that does not fit goes on two lines instead of being cut; a one-line button is ButtonHeight tall.
    private void FitButton(GUIStyle s)
    {
        s.wordWrap = true;
        s.fixedHeight = 0f;
        s.stretchHeight = true;
        RectOffset p = s.padding;
        float text = s.CalcHeight(new GUIContent("Ag"), 1000f) - p.vertical;
        int pad = Mathf.Max(2, Mathf.RoundToInt((ButtonHeight - text) * 0.5f));
        s.padding = new RectOffset(p.left, p.right, pad, pad);
    }

    private void Header(string label)
    {
        if (headerStyle == null)
        {
            headerStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = 17 };
            headerStyle.normal.textColor = new Color(1f, 0.82f, 0.3f);
        }
        if (!firstHeader) GUILayout.Space(8);
        firstHeader = false;
        GUILayout.Label(label, headerStyle);
    }

    /// <summary>The status line, also written to the log.</summary>
    private void Say(string template, params object[] args)
    {
        status = args.Length > 0 ? string.Format(template, args) : template;
        Log(status);
    }

    private static void Log(string message)
    {
        Debug.Log("[Cheats] " + message);
        GameDiagnostics.Event("Cheats", message);
    }

    // ── Speed ───────────────────────────────────────────────────────────────────────────

    private static void SetSpeed(float value)
    {
        speed = value;
        if (!GamePaused)          // the pause menu keeps time stopped; Resume sets 1 and KeepSpeed puts this back
            Time.timeScale = value;
    }

    /// <summary>The game's pause menu (Esc) is open.</summary>
    private static bool GamePaused { get { return UIPause.instance != null && UIPause.instance.isPaused; } }

    /// <summary>Something set time back to exactly 1 (a scene change, Resume): put the picked speed back.</summary>
    private static void KeepSpeed()
    {
        if (speed != 1f && Time.timeScale == 1f && !GamePaused)
            SetSpeed(speed);
    }

    // ── Hide UI ─────────────────────────────────────────────────────────────────────────

    private void SetHideUi(bool value)
    {
        hideUi = value;
        if (value)
        {
            nextUiScan = 0f;
            HideCanvases();
        }
        else
            RestoreCanvases();
    }

    /// <summary>Every root screen-space overlay canvas: moved to a display nothing draws, and put back exactly by
    /// RestoreCanvases.</summary>
    private static void HideCanvases()
    {
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas c = canvases[i];
            if (c == null || !c.isRootCanvas)
                continue;
            if (c.renderMode == RenderMode.ScreenSpaceCamera)
            {
                // The HUD (Canvas.prefab) is drawn by the camera: a display change does not hide it, so it is switched off.
                if (c.enabled && !disabledCanvases.Contains(c))
                {
                    c.enabled = false;
                    disabledCanvases.Add(c);
                }
                continue;
            }
            if (c.renderMode != RenderMode.ScreenSpaceOverlay)
                continue;
            if (c.targetDisplay != HiddenDisplay && !movedCanvases.ContainsKey(c))
            {
                movedCanvases[c] = c.targetDisplay;
                c.targetDisplay = HiddenDisplay;
            }
        }
    }

    private static void RestoreCanvases()
    {
        foreach (KeyValuePair<Canvas, int> kv in movedCanvases)
            if (kv.Key != null && kv.Key.targetDisplay == HiddenDisplay)
                kv.Key.targetDisplay = kv.Value;
        movedCanvases.Clear();
        for (int i = 0; i < disabledCanvases.Count; i++)
            if (disabledCanvases[i] != null)
                disabledCanvases[i].enabled = true;
        disabledCanvases.Clear();
    }

    // ── Scenes ──────────────────────────────────────────────────────────────────────────

    private string[] SceneNames()
    {
        if (sceneNames != null)
            return sceneNames;
        int count = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        sceneNames = new string[count];
        for (int i = 0; i < count; i++)
            sceneNames[i] = System.IO.Path.GetFileNameWithoutExtension(
                UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(i));
        return sceneNames;
    }

    /// <summary>Loads the scene and closes the panel, so it can be played at once. The run goes on (times and deaths).</summary>
    private void GoToScene(int buildIndex, string sceneName)
    {
        // (2026-12-18 #STRANDED-CHEATS2) From the pause menu: the new scene opened frozen (time stayed at 0 and its own
        // pause menu did not know it was paused, so nothing moved until Esc twice). Time runs again at the picked speed.
        if (GamePaused)
            UIPause.instance.isPaused = false;
        Time.timeScale = speed;
        UnityEngine.SceneManagement.SceneManager.LoadScene(buildIndex);
        Say("Loading {0}.", sceneName);
        SetOpen(false);
    }
}
