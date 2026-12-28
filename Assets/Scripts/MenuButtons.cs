using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// (2026-12-24 #STRANDED-MENUKEYS1) On a screen with buttons (the main menu, the pause): one button is always lit,
/// the one under the mouse or the one picked with W / S, the arrows or a gamepad; Enter, Space or the gamepad presses it.
/// It plays the hover and click sounds. The buttons are found by themselves; their colours are on each Button.
/// A button with Navigation = None (the title, which also starts the game) is never lit; it only plays the click.
/// (2026-12-24 #SFX-RELEASE1) The click is heard when the mouse button comes up, together with the action. With the keys or a
/// gamepad both come with the press.
/// (2026-12-24 #MENU-KEYHELD1) The key that pressed a button was only forgotten if somebody asked while it was up, and nobody
/// did: after New Game or Resume with Enter or Space, Space did nothing in the game any more. It is now watched every frame.
/// (2026-12-26 #STICK-HELD1) A stick or arrow already held when the screen opens (steering) took the light off Resume at once, and A
/// left the level. The keys and the gamepad wait until it is let go.
/// </summary>
public class MenuButtons : MonoBehaviour
{
    private const float QuietTime = 0.15f;   // a screen that opens under the mouse makes no hover sound

    [Tooltip("The button that is lit when the screen opens.")]
    public Button firstButton;
    [Tooltip("Seconds before the keys and the gamepad work here. For a screen that opens by itself while the "
        + "keys are in use. The mouse always works.")]
    [Range(0f, 2f)] public float keysWait = 0f;
    [Tooltip("Played when a button lights up: the mouse over it, or the keys or gamepad moving to it.")]
    public AudioClip hoverSound;
    [Tooltip("Played when a button is pressed.")]
    public AudioClip clickSound;

    private static AudioSource speaker;
    private static bool pressHeld;

    private readonly List<Button> buttons = new List<Button>();
    private float shownAt;
    private bool ready;
    private bool quiet;
    private GameObject selected;   // to light it again after a click on nothing
    private GameObject underMouse;
    private bool stickWaits;       // (#STICK-HELD1)

    /// <summary>The key that pressed a button is still down: Resume with Space must not fire the engine.</summary>
    public static bool PressStillHeld
    {
        get
        {
            if (pressHeld && !Input.GetButton("Submit"))
                pressHeld = false;
            return pressHeld;
        }
    }

    void Awake()
    {
        GetComponentsInChildren(true, buttons);
        for (int i = 0; i < buttons.Count; i++)
        {
            // (2026-12-28 #MENU-PRESS1, #MENU-BLINK1) A press is seen before it does its action; a button that goes to another
            // scene blinks while its sound lasts. The sound is heard at once: its listener goes after Hold.
            GameButtonPress.Hold(buttons[i], clickSound != null ? clickSound.length : 0f, "StartGame", "QuitGame", "RestartLevel", "MainMenu");
            buttons[i].onClick.AddListener(Pressed);
            if (buttons[i].navigation.mode != Navigation.Mode.None)
                buttons[i].gameObject.AddComponent<Relay>().menu = this;
        }
    }

    void OnEnable()
    {
        shownAt = Time.unscaledTime;
        ready = false;
        selected = null;
        underMouse = null;
        stickWaits = true;
        LookAtTheStick();
    }

    /// <summary>(#STICK-HELD1) The Event System moves the light with a stick that is only held.</summary>
    private void LookAtTheStick()
    {
        if (StrandedInTheDepthsCheatPanel.BlocksGameInput)
            stickWaits = true;
        else if (Mathf.Abs(Input.GetAxisRaw("Vertical")) < 0.5f)
            stickWaits = false;
        if (EventSystem.current != null)
            EventSystem.current.sendNavigationEvents = !stickWaits;
    }

    void OnDisable()
    {
        EventSystem events = EventSystem.current;
        if (events != null && !events.alreadySelecting && selected != null && events.currentSelectedGameObject == selected)
            events.SetSelectedGameObject(null);
    }

    void Update()
    {
        LookAtTheStick();
        EventSystem events = EventSystem.current;
        if (events == null)
            return;
        if (!ready)
        {
            if (Time.unscaledTime - shownAt < keysWait)
            {
                if (events.currentSelectedGameObject != null)
                    events.SetSelectedGameObject(null);
                return;
            }
            ready = true;
            selected = underMouse != null ? underMouse : firstButton != null ? firstButton.gameObject : null;
        }
        if (events.currentSelectedGameObject == null && selected != null)
        {
            quiet = true;
            events.SetSelectedGameObject(selected);
            quiet = false;
        }
    }

    private void MouseOver(GameObject button)
    {
        underMouse = button;
        EventSystem events = EventSystem.current;
        if (ready && events != null && !events.alreadySelecting && events.currentSelectedGameObject != button)
            events.SetSelectedGameObject(button);
    }

    private void Selected(GameObject button)
    {
        selected = button;
        if (ready && !quiet && Time.unscaledTime - shownAt > keysWait + QuietTime && !GameFingerHover.Quiet)   // (2026-12-28 #FINGER-HOVER1) a finger does not hover
            Play(hoverSound);
    }

    private void Pressed()
    {
        pressHeld = Input.GetButton("Submit");
        Speaker();   // its KeyWatch forgets the key when it comes up
        Play(clickSound);
        Play(clickSound);   // (2026-12-28 #MENU-LOUD1) twice at once: one alone was lost under the music
    }

    /// <summary>(2026-12-28 #PAUSE-SOUND1) The pause opens, or closes with its key. The sounds are in the settings.</summary>
    public static void PauseSound(bool opens)
    {
        Play(opens ? StrandedInTheDepthsSettings.Current.pauseOpenSound : StrandedInTheDepthsSettings.Current.pauseCloseSound);
    }

    /// <summary>One speaker for every scene: the click of a button that changes the scene is heard to its end.</summary>
    private static void Play(AudioClip clip)
    {
        if (clip == null)
            return;
        Speaker();
        speaker.clip = clip;   // only so that Unity does not unload it, half heard, when the scene changes
        speaker.PlayOneShot(clip, StrandedInTheDepthsSettings.MenuVolume);
    }

    private static void Speaker()
    {
        if (speaker != null)
            return;
        GameObject go = new GameObject("Menu Sounds");
        DontDestroyOnLoad(go);
        speaker = go.AddComponent<AudioSource>();
        speaker.playOnAwake = false;
        speaker.spatialBlend = 0f;
        go.AddComponent<KeyWatch>();
    }

    /// <summary>(#MENU-KEYHELD1) Sees the key come up, in every scene, whether or not somebody asks PressStillHeld.</summary>
    private class KeyWatch : MonoBehaviour
    {
        void Update()
        {
            if (pressHeld && !Input.GetButton("Submit"))
                pressHeld = false;
        }
    }

    /// <summary>Tells the screen when the mouse enters one of its buttons and when one is lit.</summary>
    private class Relay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler
    {
        public MenuButtons menu;

        public void OnPointerEnter(PointerEventData eventData) { menu.MouseOver(gameObject); }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (menu.underMouse == gameObject)
                menu.underMouse = null;
        }

        public void OnSelect(BaseEventData eventData) { menu.Selected(gameObject); }
    }
}
