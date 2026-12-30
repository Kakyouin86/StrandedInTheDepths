using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// (2026-12-25 #TOUCH1) The rocket with fingers, for a phone or tablet that plays the web build. Left thumb: two arrows that turn
/// it (the thumb slides from one to the other without lifting). Right thumb: the engine, held. Each thumb has its whole side of the screen. Pause at the top left.
/// Movement and UIPause ask here next to their keys.
/// <para>With a mouse, keys or a gamepad nothing here does anything: a finger has to touch the screen first (or the game runs on a
/// phone). Settings > Touch Controls turns it off.</para>
/// <para>The buttons are the prefab Resources/Touch Controls: their places, sizes and colours are changed there. It makes itself
/// once; nothing to place in a scene.</para>
/// <para>(2026-12-26 #AUTO-PAUSE1) A finger that was down when the page was hidden does nothing until it touches again: the
/// browser may never say that it was lifted, and the engine would stay on.</para>
/// </summary>
public class TouchRocket : MonoBehaviour
{
    public enum Job { TurnLeft, TurnRight, Engine, Pause }

    [Serializable]
    public class TouchButton
    {
        [Tooltip("What the button does.")]
        public Job job;
        [Tooltip("Its place on the screen: what a finger has to touch (Finger Reach adds a margin).")]
        public RectTransform area;
        [Tooltip("Its picture: it takes the colours below.")]
        public Graphic picture;
    }

    [Tooltip("The object with all the buttons. On only while a level is flown with fingers.")]
    public GameObject buttonsRoot;
    [Tooltip("The buttons.")]
    public TouchButton[] buttons = new TouchButton[0];
    [Tooltip("How far from a button (units of the canvas, 1080 = the height of the screen) a finger still counts as on it.")]
    [Min(0f)] public float fingerReach = 50f;
    [Tooltip("Colour of a button at rest.")]
    public Color restColor = new Color(1f, 1f, 1f, 0.45f);
    [Tooltip("Colour of a button with a finger on it.")]
    public Color pressedColor = new Color(1f, 1f, 1f, 0.95f);

    private const string PrefabName = "Touch Controls";
    private const int Jobs = 4;

    private static TouchRocket instance;
    private static bool fingerSeen;

    private readonly Dictionary<int, Job> owners = new Dictionary<int, Job>();   // finger > the button it came down on
    private readonly List<int> forgotten = new List<int>();   // (#AUTO-PAUSE1) fingers from before the page was hidden
    private readonly bool[] held = new bool[Jobs];
    private readonly Vector3[] corners = new Vector3[4];
    private readonly GameTouchFit fit = new GameTouchFit();   // (#TOUCH-EDGES1) the buttons on the black bars of a phone
    private const string DustName = "Particle System Dust Storm";
    private int readFrame = -1;
    private bool pauseDown;
    private bool shown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
        fingerSeen = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Spawn()
    {
        TouchRocket prefab = Resources.Load<TouchRocket>(PrefabName);
        if (prefab == null)
            return;
        instance = Instantiate(prefab);
        instance.name = PrefabName;
        DontDestroyOnLoad(instance.gameObject);
        instance.Show(false);
        SceneManager.sceneLoaded += (scene, mode) => RestDust(scene);
    }

    // (2026-12-29 #DUST-SORT2) A phone does not put the grains of the dust storm in order of distance in every frame: the picture is
    // the same. A computer does, as always.
    private static void RestDust(Scene scene)
    {
        if (!OnPhoneOrTablet)
            return;
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (ParticleSystemRenderer dust in root.GetComponentsInChildren<ParticleSystemRenderer>(true))
                if (dust.name == DustName)
                    dust.sortMode = ParticleSystemSortMode.None;
    }

    /// <summary>The game is played with fingers: it runs on a phone or tablet, or a finger has touched the screen.</summary>
    public static bool InUse
    {
        get
        {
            bool byFinger = FingerSeen || Application.isMobilePlatform;   // looks at the fingers even with Touch Controls off
            return byFinger && StrandedInTheDepthsSettings.TouchControlsOn;
        }
    }

    private static bool FingerSeen { get { return fingerSeen |= GameFingers.Count > 0; } }

    /// <summary>(#AUTO-PAUSE1) A phone or tablet, not a computer with a touch screen. An iPad says it is a Mac, but no Mac has
    /// fingers on its screen.</summary>
    public static bool OnPhoneOrTablet
    {
        get { return Application.isMobilePlatform || (FingerSeen && SystemInfo.operatingSystem.Contains("Mac")); }
    }

    /// <summary>(#AUTO-PAUSE1) The fingers that are down now count again only when they touch again.</summary>
    public static void ForgetFingers()
    {
        if (instance == null)
            return;
        instance.owners.Clear();
        instance.forgotten.Clear();
        for (int i = 0; i < GameFingers.Count; i++)
            instance.forgotten.Add(GameFingers.Get(i).fingerId);
    }

    /// <summary>(#AUTO-PAUSE1) A forgotten finger that lifted, or came down again, is a finger like any other.</summary>
    private void RememberFingers()
    {
        for (int f = forgotten.Count - 1; f >= 0; f--)
        {
            bool stillDown = false;
            for (int i = 0; i < GameFingers.Count; i++)
            {
                Touch touch = GameFingers.Get(i);
                stillDown |= touch.fingerId == forgotten[f] && (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary);
            }
            if (!stillDown)
                forgotten.RemoveAt(f);
        }
    }

    // (2026-12-28 #TOUCH-STICK1) A stick instead of the two arrows, if the player chose it in the pause.
    private readonly GameTouchStick stick = new GameTouchStick();
    private TouchButton leftArrow, rightArrow;

    /// <summary>-1 (left) to 1 (right): how far the stick is pushed. 0 with the arrows.</summary>
    public static float StickTurn
    {
        get
        {
            if (instance == null)
                return 0f;
            instance.Read();
            return instance.stick.Across;
        }
    }

    private void KeepStick()
    {
        bool on = GameTouchStick.Chosen && leftArrow != null && rightArrow != null;
        stick.Show(on);
        if (on)
            stick.RestOver(leftArrow.area, rightArrow.area);
        if (leftArrow != null && leftArrow.picture != null)
            leftArrow.picture.enabled = !on;
        if (rightArrow != null && rightArrow.picture != null)
            rightArrow.picture.enabled = !on;
    }

    private static Sprite PictureOf(TouchButton button)
    {
        Image image = button != null ? button.picture as Image : null;
        return image != null ? image.sprite : null;
    }

    public static bool TurnLeft { get { return IsHeld(Job.TurnLeft); } }
    public static bool TurnRight { get { return IsHeld(Job.TurnRight); } }
    public static bool Engine { get { return IsHeld(Job.Engine); } }

    /// <summary>A finger came down on the pause button in this frame.</summary>
    public static bool PauseDown
    {
        get
        {
            if (instance == null)
                return false;
            instance.Read();
            return instance.pauseDown;
        }
    }

    private static bool IsHeld(Job job)
    {
        if (instance == null)
            return false;
        instance.Read();
        return instance.held[(int)job];
    }

    private void Awake()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            // (#TOUCH-BIG1) On the bar of a phone the two arrows would shrink to fit side by side: they stay big, over a bit of the picture,
            // and just above the fuel can.
            if (buttons[i].job == Job.TurnLeft)
                fit.Add(buttons[i].area, new Vector2(8f, 324f), 1.05f);
            else if (buttons[i].job == Job.TurnRight)
                fit.Add(buttons[i].area, new Vector2(272f, 324f), 1.05f);
            else
                fit.Add(buttons[i].area);
            if (buttons[i].job == Job.TurnLeft)
                leftArrow = buttons[i];
            else if (buttons[i].job == Job.TurnRight)
                rightArrow = buttons[i];
        }
        if (buttonsRoot != null)
            stick.Build(buttonsRoot.transform);
    }

    private void Update()
    {
        Read();
        if (!shown)
            return;
        stick.Paint(restColor, pressedColor);
        for (int i = 0; i < buttons.Length; i++)
            if (buttons[i].picture != null)
                buttons[i].picture.color = held[(int)buttons[i].job] ? pressedColor : restColor;
    }

    /// <summary>In a level, flying: not in the pause, nor in the seconds after a crash or a landing.</summary>
    private static bool Wanted()
    {
        return InUse && Movement.instance != null && Movement.instance.isActiveAndEnabled
            && (UIPause.instance == null || !UIPause.instance.isPaused || UIPause.instance.IsCounting)   // (2026-12-30 #RESUME-TOUCH1) back as the count after the pause starts
            && !StrandedVibration.PlayedWithGamepad && !StrandedInTheDepthsCheatPanel.BlocksGameInput;
    }

    private void Show(bool on)
    {
        shown = on;
        if (buttonsRoot != null && buttonsRoot.activeSelf != on)
            buttonsRoot.SetActive(on);
        if (!on)
        {
            owners.Clear();
            stick.Release();
        }
    }

    /// <summary>Once a frame: which buttons have a finger on them.</summary>
    private void Read()
    {
        if (readFrame == Time.frameCount)
            return;
        readFrame = Time.frameCount;
        Array.Clear(held, 0, Jobs);
        pauseDown = false;
        RememberFingers();   // in the pause too
        if (StrandedInTheDepthsCheatPanel.BlocksGameInput)
            ForgetFingers();   // (2026-12-26 #CHEAT-HELD1) nor does a finger from when the panel was open
        bool on = Wanted();
        if (on != shown)
            Show(on);
        if (!on)
            return;
        fit.Keep(GameScreenShape.CurrentRect.x);   // (#TOUCH-EDGES1)
        KeepStick();
        if (GameFingers.Count == 0)
            owners.Clear();
        for (int i = 0; i < GameFingers.Count; i++)
        {
            Touch touch = GameFingers.Get(i);
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                owners.Remove(touch.fingerId);
                continue;
            }
            if (forgotten.Contains(touch.fingerId))
                continue;
            Job job;
            if (touch.phase == TouchPhase.Began || !owners.TryGetValue(touch.fingerId, out job))
            {
                TouchButton first = Nearest(touch.position, fingerReach, false);
                if (first != null)
                    job = first.job;
                else if (!InThumbZone(touch.position, out job))
                    continue;
                owners[touch.fingerId] = job;
                pauseDown |= job == Job.Pause && touch.phase == TouchPhase.Began;
            }
            if (job == Job.Engine)
                held[(int)Job.Engine] = true;   // a thumb drifts without looking: the engine stays on until it lifts
            else if (job != Job.Pause && GameTouchStick.Chosen)
                stick.Follow(touch.fingerId, touch.position);
            else if (job != Job.Pause)
            {
                TouchButton arrow = Nearest(touch.position, float.MaxValue, true);
                if (arrow != null)
                    held[(int)arrow.job] = true;
            }
        }
        stick.EndOfFingers();
    }

    /// <summary>(2026-12-27 #TOUCH-BIG1) A thumb need not look for its button: anywhere on the left part of the screen turns (the
    /// nearest arrow), anywhere on the right part is the engine. Not at the top, where the pause is, nor in the middle.</summary>
    private static bool InThumbZone(Vector2 point, out Job job)
    {
        float x = point.x / Screen.width;
        job = x < 0.5f ? Job.TurnLeft : Job.Engine;
        return point.y < Screen.height * 0.75f && (x < 0.4f || x > 0.6f);
    }

    /// <summary>The nearest button to the point within the reach (canvas units), or the nearest arrow.</summary>
    private TouchButton Nearest(Vector2 point, float reach, bool arrowsOnly)
    {
        TouchButton best = null;
        float bestDistance = reach;
        for (int i = 0; i < buttons.Length; i++)
        {
            TouchButton button = buttons[i];
            if (button.area == null || (arrowsOnly && button.job != Job.TurnLeft && button.job != Job.TurnRight))
                continue;
            button.area.GetWorldCorners(corners);   // an overlay canvas: pixels of the screen
            float unit = Mathf.Max(0.001f, button.area.lossyScale.y);
            Vector2 gap = new Vector2(Mathf.Max(corners[0].x - point.x, point.x - corners[2].x, 0f),
                Mathf.Max(corners[0].y - point.y, point.y - corners[2].y, 0f));
            float distance = gap.magnitude / unit;
            if (distance > bestDistance || (best != null && distance >= bestDistance))
                continue;
            best = button;
            bestDistance = distance;
        }
        return best;
    }
}
