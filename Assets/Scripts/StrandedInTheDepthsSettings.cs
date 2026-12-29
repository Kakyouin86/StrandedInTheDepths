using UnityEngine;

/// <summary>
/// (2026-12-16 #SOCIAL1) The game's own settings, edited in the Inspector: Assets/Resources/StrandedInTheDepthsSettings.asset
/// (Tools > Stranded In The Depths Settings selects it). Every option is an enum. While the asset does not exist, the defaults
/// below are used. Read live: a change made in the Inspector during Play shows at once.
/// (2026-12-17 #STRANDED-SETTINGS1) Cheat panel, typed cheat codes and logo options added; the Inspector
/// (StrandedInTheDepthsSettingsEditor) also has the cheat panel's buttons as "QA cheats (Play only)", and "Restore Defaults"
/// on top puts back the values written here.
/// </summary>
public class StrandedInTheDepthsSettings : ScriptableObject
{
    public const string ResourcesName = "StrandedInTheDepthsSettings";

    /// <summary>The social icons (itch.io, Instagram, YouTube).</summary>
    public enum SocialIconsMode
    {
        [Tooltip("The icons are not shown.")]
        Hidden = 0,
        [Tooltip("The icons are shown.")]
        Shown = 1,
    }

    /// <summary>What happens when the rocket leaves the level (2026-12-18 #STRANDED-ESCAPE1).</summary>
    public enum OutOfLevelRule
    {
        [Tooltip("Out past the level's edge (the camera's limit) = a crash: one death more, the level again.")]
        Crash = 0,
        [Tooltip("Nothing happens, as in v2.0: the rocket falls out of the level for good (Pause > Restart Level).")]
        Nothing = 1,
    }

    /// <summary>How the rocket keeps its depth (2026-12-18 #STRANDED-PLANE1).</summary>
    public enum RocketDepth
    {
        [Tooltip("The rocket always stays at its starting depth: hits can never push it deeper or nearer.")]
        Locked = 0,
        [Tooltip("As in v2.0: a hit can push the rocket deeper or nearer (behind the cave walls).")]
        Free = 1,
    }

    /// <summary>When the launch pad fills the tank (2026-12-18 #STRANDED-PADFUEL1).</summary>
    public enum PadRefuel
    {
        [Tooltip("The tank keeps filling while the rocket rests on the launch pad.")]
        WhileTouching = 0,
        [Tooltip("As in v2.0: only when the rocket touches the pad; out of fuel on it, the rocket could stay there for good.")]
        OnTouchOnly = 1,
    }

    /// <summary>The sound a typed cheat code plays (2026-12-18 #CHEAT-SFX1). Made by Tools/make_cheat_sfx.py.</summary>
    public enum CheatSoundMode
    {
        [Tooltip("No sound, as in v2.0.")]
        Off = 0,
        [Tooltip("Cheat - Secret Chime: three bell notes going up, the last one ringing.")]
        SecretChime = 1,
        [Tooltip("Cheat - Power Up: a fast arpeggio up on soft notes.")]
        PowerUp = 2,
        [Tooltip("Cheat - Sparkle: six tiny glassy notes, down then up.")]
        Sparkle = 3,
        [Tooltip("Cheat - Soft Confirm: two round wooden notes. The plainest.")]
        SoftConfirm = 4,
    }

    /// <summary>The sound file of each Cheat Sound choice (2026-12-18 #CHEAT-SFX1).</summary>
    [System.Serializable]
    public class CheatSoundClips
    {
        [Tooltip("The sound of the choice Secret Chime.")]
        public AudioClip secretChime;
        [Tooltip("The sound of the choice Power Up.")]
        public AudioClip powerUp;
        [Tooltip("The sound of the choice Sparkle.")]
        public AudioClip sparkle;
        [Tooltip("The sound of the choice Soft Confirm.")]
        public AudioClip softConfirm;

        /// <summary>The file of a choice; null for Off or an empty slot.</summary>
        public AudioClip For(CheatSoundMode mode)
        {
            switch (mode)
            {
                case CheatSoundMode.SecretChime: return secretChime;
                case CheatSoundMode.PowerUp: return powerUp;
                case CheatSoundMode.Sparkle: return sparkle;
                case CheatSoundMode.SoftConfirm: return softConfirm;
                default: return null;
            }
        }
    }

    /// <summary>An option that is on or off. (2026-12-17 #STRANDED-SETTINGS1)</summary>
    public enum OnOff
    {
        Off = 0,
        On = 1,
    }

    // (2026-12-17 #STRANDED-CHEATS1) Leo: "f2, settings, cheats". Same panel, key and switch as the other games.
    [Header("Cheat panel (every build, release too)")]
    [Tooltip("The Cheat Panel Key (F2 by default) opens the cheat panel in EVERY build, release too: next level, restart, "
        + "finish the level, no crash, infinite fuel, refuel, reset the run, game speed, hide UI, go to scene. Off = no cheat "
        + "panel (nothing opens, every cheat back to normal). The Cheat Panel Key again, Esc or a click outside the panel "
        + "closes it (that Esc does not pause the game).")]
    public OnOff cheatPanel = OnOff.On;

    [Tooltip("The key that opens and closes the cheat panel (default F2: F1 opens the browser's help in the web build). Any key; "
        + "pick one the game does not use (Space, A, D, the arrows and Esc are the game's). While the panel is open, Esc or a click "
        + "outside it also closes it. This key never skips the Osaka Studios logo or a \"press any key\" screen. Live in Play.")]
    public KeyCode cheatPanelKey = KeyCode.F2;

    // (2026-12-17 #STRANDED-CHEATS1) The two codes the game always had (CheatJumpingLevels, CheatDisableCollisions on the
    // Player Rocket), now with a switch.
    [Tooltip("The two cheat codes typed during a level, as in v2.0: I D K F A = next level (after 2 seconds), "
        + "I D D Q D = no crash on / off (the same switch as the panel's No crash). On (default) = they work, as before. "
        + "Off = typing them does nothing. Live in Play.")]
    public OnOff typedCheatCodes = OnOff.On;

    // (2026-12-18 #CHEAT-SFX1) Leo: "agregar un sfx o varios (enum a seleccionar en settings) para cuando activo un cheat".
    // Only the typed codes (they give no other sign that they worked); the F2 panel stays silent (Leo's choice).
    [Tooltip("The sound a typed cheat code plays when it is typed (IDKFA, IDDQD on and off). Off = no sound, as in v2.0. "
        + "The four are soft and about as loud as the game's Success sound. The files are in Cheat Sound Clips below "
        + "(Assets/SFX & Music/Cheat - ..., made by Tools/make_cheat_sfx.py). Live in Play: below, \"Test the cheat sound\" "
        + "plays the one chosen (Play only).")]
    public CheatSoundMode cheatSound = CheatSoundMode.SecretChime;
    [Tooltip("Volume of the cheat sound, 0 to 1 (1 = as the file is). Live in Play.")]
    [Range(0f, 1f)] public float cheatVolume = 1f;
    [Tooltip("The sound file of each choice of Cheat Sound. Set already; Restore Defaults keeps them.")]
    public CheatSoundClips cheatSoundClips = new CheatSoundClips();

    // (2026-12-24 #STRANDED-MENUKEYS1)
    [Header("Menus")]
    [Tooltip("How loud the hover and click sounds of the main menu and the pause are. 0 = silent. Which sounds: the Menu "
        + "Buttons component of each screen. Live in Play.")]
    [Range(0f, 1f)] public float menuVolume = 1f;
    // (2026-12-28 #PAUSE-SOUND1)
    [Tooltip("Played when the pause opens, at the volume of the other menu sounds. Empty = silent. Live in Play.")]
    public AudioClip pauseOpenSound;
    [Tooltip("Played when the pause closes with its key (the button Resume has its own sound). Empty = silent. Live in Play.")]
    public AudioClip pauseCloseSound;

    /// <summary>When the mouse pointer hides. (2026-12-24 #CURSOR-HIDE1)</summary>
    public enum MousePointerMode
    {
        [Tooltip("Never hidden.")]
        AlwaysVisible = 0,
        [Tooltip("Hidden when a key is used, back when the mouse moves. In the editor too.")]
        HiddenWithKeys = 1,
        [Tooltip("The same, in a build only. In the editor the pointer always shows.")]
        HiddenInBuildsOnly = 2,
    }

    [Header("Mouse")]
    [Tooltip("The mouse pointer. Hidden In Builds Only (default): in a build it hides when a key is used and comes back when the "
        + "mouse moves or clicks; in the editor it always shows. Hidden With Keys: in the editor too. Always Visible: never "
        + "hidden. The pause and the cheat panel always show it. Live in Play.")]
    public MousePointerMode mousePointer = MousePointerMode.HiddenInBuildsOnly;

    /// <summary>What may vibrate. (2026-12-25 #VIBRATE1)</summary>
    public enum VibrationMode
    {
        [Tooltip("Nothing vibrates.")]
        Off = 0,
        [Tooltip("The gamepad only.")]
        GamepadOnly = 1,
        [Tooltip("The phone only.")]
        PhoneOnly = 2,
        [Tooltip("The gamepad or the phone: the one that is being played with.")]
        GamepadAndPhone = 3,
    }

    // (2026-12-25 #TOUCH1 #VIBRATE1) Leo: "segui con Stranded. Tambien Rumble para el joystick, y mandale a la version mobile".
    [Header("Touch (phone and tablet)")]
    [Tooltip("On (default) = on a phone or tablet the levels show buttons for the thumbs: turn at the left (a stick or arrows, the pause changes one for the other), the engine at the right, "
        + "pause at the top left. With a mouse, keys or a gamepad nothing changes: it starts with the first finger on the screen. "
        + "Off = no buttons. Their places and colours: the prefab Resources/Touch Controls. Live in Play.")]
    public OnOff touchControls = OnOff.On;
    [Tooltip("(2026-12-26 #AUTO-PAUSE1) On (default) = on a phone or tablet the game pauses by itself when its page is hidden: a "
        + "call, another app or tab, a locked screen. The pause is open when the player comes back. A click outside the game does not "
        + "pause it. Off = the game goes on as soon as the page is seen again. Computers do not use it. Live in Play.")]
    public OnOff pauseWhenHidden = OnOff.On;

    [Header("Vibration")]
    [Tooltip("What vibrates with a crash, the landing, a fuel can and the empty tank: the gamepad, the phone, or both (default). Only "
        + "what is being played with. An iPhone does not let a web page vibrate it. Live in Play.")]
    public VibrationMode vibration = VibrationMode.GamepadAndPhone;
    [Tooltip("How strong all the vibrations are: 1 = as made, 0 = nothing. Live in Play.")]
    [Range(0f, 1f)] public float vibrationStrength = 1f;
    [Tooltip("The hum of the gamepad while the engine fires, 0 to 1. 0 = no hum; 0.15 (default) = soft. A phone never hums. Live in Play.")]
    [Range(0f, 1f)] public float engineVibration = 0.15f;

    [Header("Screen")]
    [Tooltip("(2026-12-18 #SCREEN-SHAPE1) How the picture fits a screen that is not 16:9 (a 16:10 laptop, 4:3, the 960x600 "
        + "web frame, 21:9). Keep 16x9 Picture = a narrower screen shows the same 16:9 picture with black bars "
        + "above and below, nothing cut; a wider one shows a little more at the sides. Exact 16x9 = always the 16:9 "
        + "picture, bars at the sides too on a wider screen (default here: the menus and backgrounds are 16:9 pictures, so a 21:9 screen showed their edges and the camera's blue). Fill Screen = no bars, as the old versions: a narrower "
        + "screen loses the sides. Live in Play. The menus and the score always fit (canvases on Expand, #UI-EXPAND1).")]
    public GameScreenShape.Mode screenShape = GameScreenShape.Mode.Exact16x9;   // the menus and backgrounds are 16:9 pictures: a wider screen showed their edges

    // (2026-12-17 #OSAKA-SKIP3) The logo's skip, in the settings as in the other games (was the bool Any Button Switches
    // Scene on the logo scene, which was on).
    [Header("Osaka Studios logo")]
    [Tooltip("How the Osaka Studios logo can be skipped. Key Button Or Click (default, as before) = any key, joystick button "
        + "or mouse click, and one tap on a phone. Key Or Button Only = clicks do not skip. No Skip = it always plays to the end. The Cheat Panel Key "
        + "and clicks on the cheat panel never skip it. Live in Play.")]
    public OsakaStudios.SkipMode osakaStudiosSkip = OsakaStudios.SkipMode.KeyButtonOrClick;

    // (2026-12-17 #STRANDED-FADE1) Leo: "a 0! ... mejor pone un slider, asi veo bien". Every level opens with a fade from
    // black; v2.0 stopped it at 10% (alpha < 0.1), so the levels stayed a little dark.
    [Header("Levels")]
    [Tooltip("How dark every level stays after its fade from black at the start: 0 (default) = no darkness, the level as it "
        + "is; 0.1 = as in v2.0 (it stopped at 10%); 1 = black. Live in Play: move it and the level changes at once. "
        + "Below, \"Test the fade\" plays the fade from black again (Play only).")]
    [Range(0f, 1f)] public float levelDarkness = 0f;

    // (2026-12-18 #STRANDED-ESCAPE1) Levels 06 and 07 have open sides near the landing pad: the rocket flew out and fell
    // for good, with no floor under it.
    [Tooltip("What happens when the rocket leaves the level: out of everything the camera can ever show (the level's "
        + "'World Boundaries' shape plus half a screen around it), plus Out Of Level Margin. Crash (default) = one death "
        + "more and the level again, as hitting a wall. "
        + "Nothing = as in v2.0: in Levels 06 and 07 the rocket could fly out and fall for good. The No crash cheat does "
        + "not cover it (the rocket would fall for good).")]
    public OutOfLevelRule outOfLevel = OutOfLevelRule.Crash;
    [Tooltip("How far (units) the rocket goes out of sight before it counts as out of the level. 0 = as soon as the "
        + "camera can no longer show its centre; 2 (default) = the whole rocket out of sight.")]
    [Range(0f, 20f)] public float outOfLevelMargin = 2f;

    // (2026-12-18 #STRANDED-PLANE1) The rocket could tip out of the flat play plane after a hit and drift behind the walls.
    [Tooltip("Locked (default) = the rocket always stays at its starting depth, a hit can never push it deeper or nearer "
        + "(behind the cave walls, where the out-of-level check does not see it). Free = as in v2.0. Read when a level "
        + "starts.")]
    public RocketDepth rocketDepth = RocketDepth.Locked;

    // (2026-12-18 #STRANDED-PADFUEL1) Out of fuel upside down on the launch pad, the rocket was stuck for good.
    [Tooltip("While Touching (default) = the launch pad keeps filling the tank while the rocket rests on it (out of fuel "
        + "upside down on the pad, turn with A / D and go). On Touch Only = as in v2.0: it fills only when the touch begins. "
        + "Live in Play.")]
    public PadRefuel launchPadRefuel = PadRefuel.WhileTouching;

    // (2026-12-24 #STRANDED-SMOOTH1) The physics moves the rocket 50 times a second.
    [Tooltip("On (default) = the rocket and the camera are drawn in between the physics steps too (50 a second), so they move in "
        + "every frame of the screen. Off = as before: on a 60 or 144 Hz screen the rocket stood still in some frames. The flight "
        + "is the same either way. Live in Play.")]
    public OnOff smoothMotion = OnOff.On;
    [Tooltip("(2026-12-24 #RESUME-CD1) Seconds counted down on the screen after Resume or Esc, with the level still stopped, to get "
        + "back to the keys. 1 (default); 0 = it goes on at once. Esc during the count opens the menu again. Live in Play.")]
    [Range(0f, 5f)] public float resumeCountdown = 1f;

    [Header("Social icons")]
    [Tooltip("The itch.io, Instagram and YouTube icons at the bottom right of the main menu. Hidden or Shown (default). "
        + "Which ones, their order and their links: the list below. Applied live, in Play and outside Play.")]
    public SocialIconsMode socialIcons = SocialIconsMode.Shown;

    // (2026-12-16 #SOCIAL-ROW1) Leo: "sacas totalmente cosas rigidas de codigo y pasa todo a settings. Todos los proyectos, con todos los iconos".
    [Tooltip("The icons from left to right: shown or hidden, the page each one opens, and arrows to change the order. They sit "
        + "together at the right, with no gap. An icon with no link is not shown. Only while the option above shows them. "
        + "Live, in Play and outside Play.")]
    public SocialIconsSettings socialIconRow = new SocialIconsSettings(
        new SocialIconEntry(SocialIcon.Itch, "https://osakastudios.itch.io/"),
        new SocialIconEntry(SocialIcon.Instagram, "https://www.instagram.com/leomonge1986/"),
        new SocialIconEntry(SocialIcon.YouTube, "https://www.youtube.com/@leomonge2626"),
        new SocialIconEntry(SocialIcon.Facebook),
        new SocialIconEntry(SocialIcon.Twitter),
        new SocialIconEntry(SocialIcon.Steam));

    /// <summary>The black fade screens while you edit. (2026-12-24 #EDIT-BLACK1)</summary>
    public enum BlackScreensMode
    {
        [Tooltip("Not drawn while you edit; a click goes through them.")]
        Hidden = 0,
        [Tooltip("Drawn over everything, as in the scene.")]
        Shown = 1,
    }

    [Header("Editor")]
    [Tooltip("The black fade screens of the logo scene and of the levels while you edit. Hidden (default) = they do not cover the "
        + "Scene view nor the Game view, and a click goes through them. Shown = drawn over everything. In Play and in builds they "
        + "are always there, and nothing in the scenes changes.")]
    public BlackScreensMode editModeBlackScreens = BlackScreensMode.Hidden;

#if UNITY_EDITOR
    /// <summary>Raised after any change in the Inspector of this asset (editor only).</summary>
    public static event System.Action EditorSettingsChanged;

    private void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () => EditorSettingsChanged?.Invoke();
    }
#endif

    /// <summary>The volume of the menu sounds (no asset: 0.7).</summary>
    public static float MenuVolume { get { return Current.menuVolume; } }

    /// <summary>The rocket and the pause with fingers (no asset: on).</summary>
    public static bool TouchControlsOn { get { return Current.touchControls == OnOff.On; } }

    /// <summary>(#AUTO-PAUSE1) A hidden page comes back paused (no asset: yes).</summary>
    public static bool PauseWhenHiddenOn { get { return Current.pauseWhenHidden == OnOff.On; } }

    /// <summary>The gamepad vibrates (no asset: yes).</summary>
    public static bool GamepadVibrationOn { get { return (Current.vibration & VibrationMode.GamepadOnly) != 0; } }

    /// <summary>The phone vibrates (no asset: yes).</summary>
    public static bool PhoneVibrationOn { get { return (Current.vibration & VibrationMode.PhoneOnly) != 0; } }

    /// <summary>How strong the vibrations are, 0 to 1 (no asset: 1).</summary>
    public static float VibrationStrength { get { return Mathf.Clamp01(Current.vibrationStrength); } }

    /// <summary>The gamepad's hum while the engine fires, 0 to 1 (no asset: 0.15).</summary>
    public static float EngineVibration { get { return Mathf.Clamp01(Current.engineVibration); } }

    /// <summary>When the mouse pointer hides (no asset: in builds only).</summary>
    public static MousePointerMode MousePointerChoice { get { return Current.mousePointer; } }

    /// <summary>(#STRANDED-SMOOTH1) The rocket is drawn in between the physics steps (no asset: yes).</summary>
    public static bool SmoothMotionOn { get { return Current.smoothMotion == OnOff.On; } }

    /// <summary>(#RESUME-CD1) Seconds counted down before the level goes on (no asset: 1).</summary>
    public static float ResumeCountdown { get { return Current.resumeCountdown; } }

    /// <summary>The row of icons while it is shown; null = hidden.</summary>
    public static SocialIconsSettings SocialRow
    {
        get { return Current.socialIcons == SocialIconsMode.Shown ? Current.socialIconRow : null; }
    }

    /// <summary>The cheat panel is allowed (no asset: on).</summary>
    public static bool CheatPanelOn { get { return Current.cheatPanel == OnOff.On; } }

    /// <summary>The key that opens / closes the cheat panel (no asset: F2).</summary>
    public static KeyCode CheatPanelKey { get { return Current.cheatPanelKey; } }

    /// <summary>The typed codes (idkfa, iddqd) work (no asset: on, as in v2.0).</summary>
    public static bool TypedCheatCodesOn { get { return Current.typedCheatCodes == OnOff.On; } }

    /// <summary>(#CHEAT-SFX1) The file of the cheat sound chosen; null when Cheat Sound is Off (or its slot is empty).</summary>
    public static AudioClip CheatSoundClip
    {
        get { return Current.cheatSoundClips != null ? Current.cheatSoundClips.For(Current.cheatSound) : null; }
    }

    /// <summary>(#CHEAT-SFX1) The cheat sound's volume, 0 to 1 (no asset: 1).</summary>
    public static float CheatVolume { get { return Mathf.Clamp01(Current.cheatVolume); } }

    /// <summary>How dark a level stays after its fade from black, 0 to 1 (no asset: 0). (#STRANDED-FADE1)</summary>
    public static float LevelDarkness { get { return Mathf.Clamp01(Current.levelDarkness); } }

    /// <summary>(#STRANDED-ESCAPE1) Leaving the level is a crash (no asset: yes).</summary>
    public static bool OutOfLevelCrashes { get { return Current.outOfLevel == OutOfLevelRule.Crash; } }

    /// <summary>(#STRANDED-ESCAPE1) How far out of sight the rocket counts as out of the level (no asset: 2).</summary>
    public static float OutOfLevelMargin { get { return Mathf.Max(0f, Current.outOfLevelMargin); } }

    /// <summary>(#STRANDED-PADFUEL1) The launch pad fills the tank while the rocket rests on it (no asset: yes).</summary>
    public static bool PadRefuelsWhileTouching { get { return Current.launchPadRefuel == PadRefuel.WhileTouching; } }

    /// <summary>(#STRANDED-PLANE1) The rocket keeps its starting depth (no asset: yes).</summary>
    public static bool RocketDepthLocked { get { return Current.rocketDepth == RocketDepth.Locked; } }

    /// <summary>(#SCREEN-SHAPE1) How the picture fits a screen that is not 16:9 (GameScreenShape reads it).</summary>
    public static GameScreenShape.Mode ScreenShape { get { return Current.screenShape; } }

    /// <summary>How the Osaka Studios logo can be skipped (no asset: key, button or click, as in v2.0).</summary>
    public static OsakaStudios.SkipMode OsakaStudiosSkip { get { return Current.osakaStudiosSkip; } }

    private static StrandedInTheDepthsSettings loaded;
    private static StrandedInTheDepthsSettings defaults;
    private static bool triedLoad;

    /// <summary>The asset in Resources, or a default instance (the values above) when there is none.</summary>
    public static StrandedInTheDepthsSettings Current
    {
        get
        {
            if (!triedLoad || (loaded == null && Application.isEditor))
            {
                loaded = Resources.Load<StrandedInTheDepthsSettings>(ResourcesName);
                triedLoad = true;
            }
            if (loaded != null) return loaded;
            if (defaults == null)
            {
                defaults = CreateInstance<StrandedInTheDepthsSettings>();
                defaults.hideFlags = HideFlags.HideAndDontSave;
            }
            return defaults;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        triedLoad = false;
        loaded = null;
    }
}
