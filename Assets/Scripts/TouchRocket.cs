using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// (2026-12-25 #TOUCH1) The rocket with fingers, for a phone or tablet that plays the web build. Left thumb: two arrows that turn
/// it (the thumb slides from one to the other without lifting). Right thumb: the engine, held. Pause at the top left.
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

    private static bool FingerSeen { get { return fingerSeen |= Input.touchCount > 0; } }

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
        for (int i = 0; i < Input.touchCount; i++)
            instance.forgotten.Add(Input.GetTouch(i).fingerId);
    }

    /// <summary>(#AUTO-PAUSE1) A forgotten finger that lifted, or came down again, is a finger like any other.</summary>
    private void RememberFingers()
    {
        for (int f = forgotten.Count - 1; f >= 0; f--)
        {
            bool stillDown = false;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                stillDown |= touch.fingerId == forgotten[f] && (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary);
            }
            if (!stillDown)
                forgotten.RemoveAt(f);
        }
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

    private void Update()
    {
        Read();
        if (!shown)
            return;
        for (int i = 0; i < buttons.Length; i++)
            if (buttons[i].picture != null)
                buttons[i].picture.color = held[(int)buttons[i].job] ? pressedColor : restColor;
    }

    /// <summary>In a level, flying: not in the pause, nor in the seconds after a crash or a landing.</summary>
    private static bool Wanted()
    {
        return InUse && Movement.instance != null && Movement.instance.isActiveAndEnabled
            && (UIPause.instance == null || !UIPause.instance.isPaused)
            && !StrandedVibration.PlayedWithGamepad && !StrandedInTheDepthsCheatPanel.BlocksGameInput;
    }

    private void Show(bool on)
    {
        shown = on;
        if (buttonsRoot != null && buttonsRoot.activeSelf != on)
            buttonsRoot.SetActive(on);
        if (!on)
            owners.Clear();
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
        if (Input.touchCount == 0)
            owners.Clear();
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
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
                if (first == null)
                    continue;
                job = first.job;
                owners[touch.fingerId] = job;
                pauseDown |= job == Job.Pause && touch.phase == TouchPhase.Began;
            }
            if (job == Job.Engine)
                held[(int)Job.Engine] = true;   // a thumb drifts without looking: the engine stays on until it lifts
            else if (job != Job.Pause)
            {
                TouchButton arrow = Nearest(touch.position, float.MaxValue, true);
                if (arrow != null)
                    held[(int)arrow.job] = true;
            }
        }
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
