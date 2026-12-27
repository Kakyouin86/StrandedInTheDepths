using UnityEngine;
#if (UNITY_WEBGL && !UNITY_EDITOR) || UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System.Runtime.InteropServices;
#endif

/// <summary>
/// (2026-12-25 #VIBRATE1) The gamepad and the phone vibrate with the rocket: a crash, the landing, a fuel can, the empty tank, and,
/// on the gamepad only, a soft hum while the engine fires. Only what is being played with: the gamepad if it was used last, the
/// phone if a finger was; with the keys nothing.
/// <para>Settings > Vibration chooses which devices may and how strong. The gamepads need Windows (Xbox and compatible) or a browser
/// that lets a page vibrate them. An iPhone does not let a web page vibrate it.</para>
/// <para>It makes itself once; nothing to place in a scene.</para>
/// </summary>
public class StrandedVibration : MonoBehaviour
{
    private enum Device { Keys, Gamepad, Fingers }

    private const float HumSeconds = 0.15f;
    private const float StickUsed = 0.3f;

    private static StrandedVibration instance;
    private static Device device;
    private float busyUntil;   // a hum never cuts a crash
    private float nextHum;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
        device = Device.Keys;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Spawn()
    {
        GameObject go = new GameObject("Vibration");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<StrandedVibration>();
    }

    /// <summary>The gamepad was used last: the buttons for the fingers hide.</summary>
    public static bool PlayedWithGamepad { get { return device == Device.Gamepad; } }

    // Strength 0-1, seconds.
    public static void Crash() { Play(1f, 0.5f); }
    public static void Landed() { Play(0.5f, 0.3f); }
    public static void FuelCan() { Play(0.35f, 0.1f); }
    public static void OutOfFuel() { Play(0.6f, 0.25f); }

    private static void Play(float strength, float seconds)
    {
        if (instance == null)
            return;
        instance.busyUntil = Time.unscaledTime + seconds;
        instance.Shake(strength * StrandedInTheDepthsSettings.VibrationStrength, seconds);
    }

    private void Shake(float strength, float seconds)
    {
        strength = Mathf.Clamp01(strength);
        if (strength <= 0f)
            return;
        if (device == Device.Gamepad && StrandedInTheDepthsSettings.GamepadVibrationOn)
            ShakePad(strength, seconds);
        else if (device == Device.Fingers && StrandedInTheDepthsSettings.PhoneVibrationOn)
            ShakePhone(Mathf.Clamp(Mathf.RoundToInt(seconds * 1000f * strength), 12, 500));   // a phone has no strength: a weaker one is shorter
    }

    private void Update()
    {
        LookAtTheHands();
        Movement rocket = Movement.instance;
        float hum = StrandedInTheDepthsSettings.EngineVibration * StrandedInTheDepthsSettings.VibrationStrength;
        if (device == Device.Gamepad && hum > 0f && Time.unscaledTime >= nextHum && Time.unscaledTime >= busyUntil && Time.timeScale > 0f
            && rocket != null && rocket.isActiveAndEnabled && rocket.isMoving)
        {
            nextHum = Time.unscaledTime + HumSeconds * 0.7f;
            Shake(hum, HumSeconds);
        }
        StopInTime();
    }

    /// <summary>What was used last.</summary>
    private static void LookAtTheHands()
    {
        if (GameFingers.Count > 0)
        {
            device = Device.Fingers;
            return;
        }
        for (KeyCode button = KeyCode.JoystickButton0; button <= KeyCode.JoystickButton19; button++)
            if (Input.GetKey(button))
            {
                device = Device.Gamepad;
                return;
            }
        bool turnKeys = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);
        if (!turnKeys && Mathf.Abs(Input.GetAxisRaw("Horizontal")) > StickUsed)   // the axis is the arrows, A / D and the stick
            device = Device.Gamepad;
        else if (Input.anyKeyDown && !Input.GetMouseButtonDown(0))   // the browser also reports a finger as the mouse
            device = Device.Keys;
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void GameVibrationPhone(int milliseconds);
    [DllImport("__Internal")] private static extern void GameVibrationPad(int pad, float strong, float weak, int milliseconds);

    private void ShakePad(float strength, float seconds)
    {
        GameVibrationPad(-1, strength, strength, Mathf.RoundToInt(seconds * 1000f));   // -1 = the gamepad used last
    }

    private void ShakePhone(int milliseconds) { GameVibrationPhone(milliseconds); }

    private void StopInTime() { }
#elif UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    // Unity's old input has no vibration: Windows itself does it. It does not stop alone, so the time is counted here.
    [StructLayout(LayoutKind.Sequential)]
    private struct Motors { public ushort strong, weak; }

    [DllImport("xinput1_4.dll")] private static extern int XInputSetState(int index, ref Motors motors);

    private const int Ports = 4;
    private bool missing;      // a Windows without that library
    private bool shaking;
    private float shakeUntil;

    private void ShakePad(float strength, float seconds)
    {
        Set(strength);
        shaking = !missing;
        shakeUntil = Time.unscaledTime + seconds;
    }

    /// <summary>Every connected gamepad: this game has one player.</summary>
    private void Set(float strength)
    {
        if (missing)
            return;
        try
        {
            Motors motors = new Motors { strong = (ushort)(strength * 65535f), weak = (ushort)(strength * 65535f) };
            for (int port = 0; port < Ports; port++)
                XInputSetState(port, ref motors);
        }
        catch (System.Exception e)
        {
            missing = true;
            Debug.LogWarning("[Vibration] This Windows cannot vibrate a gamepad: " + e.Message);
        }
    }

    private void StopInTime()
    {
        if (shaking && Time.unscaledTime >= shakeUntil)
        {
            shaking = false;
            Set(0f);
        }
    }

    private void OnDestroy()   // closing the game, or leaving Play, in the middle of one
    {
        if (shaking)
            Set(0f);
    }

    private void ShakePhone(int milliseconds) { }
#else
    private void ShakePad(float strength, float seconds) { }

    private void ShakePhone(int milliseconds) { }

    private void StopInTime() { }
#endif
}
