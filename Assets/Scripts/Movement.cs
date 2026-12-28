using UnityEngine;

/// <summary>
/// The rocket's controls: Space, up arrow or the gamepad's first button fire the main engine (a push along the rocket's
/// up); A / D, left / right arrows or the left stick turn it. The
/// engine sound and the three flames follow the keys. On the Player Rocket prefab, with CollisionHandler, SceneMan and
/// FuelSystem.
/// (2026-12-17 #STRANDED-MOVE1) "Is moving" / "Is not moving" were written to the log every frame (thousands of lines a
/// minute in the build's log); out of fuel with Space held, the flame and the engine sound went on while the rocket fell;
/// StopAll stops engine, flames and sound when the rocket crashes or lands (they went on during the 2 seconds before
/// the next scene).
/// (2026-12-18 #STRANDED-PLANE1) Turning cleared every rotation lock of the Rigidbody (freezeRotation = false clears all
/// three, also the X and Y locks the Player Rocket prefab sets), so after the first A / D a hit could tip the rocket out
/// of the flat play plane and send it deeper or nearer, behind the cave walls. Turning now puts back the prefab's locks,
/// and Settings > Levels > Rocket Depth (Locked, default) also keeps it at its starting depth. The engine sound stops
/// while the game is paused (before: Space held kept it playing).
/// (2026-12-24 #STRANDED-SMOOTH1) Settings > Levels > Smooth Motion (On, default): the physics moves the rocket 50 times a
/// second, and on a 60 or 144 Hz screen it stood still in some frames; now it is also drawn in between (Unity's Interpolate).
/// For that the turn has to go through the physics: writing the Transform every frame cancels it.
/// (2026-12-25 #TOUCH1) On a phone or tablet the buttons on the screen fly it too (TouchRocket).
/// (2026-12-24 #CHEAT-INPUT1) The keys do not fly the rocket while the cheat panel is open, nor the Space that pressed Resume.
/// (2026-12-26 #CHEAT-HELD1) A key, button or stick still held when the panel closes does nothing until it is let go.
/// </summary>
public class Movement : MonoBehaviour
{
    Rigidbody rb;
    AudioSource audioSource;

    [Tooltip("Push of the main engine (Space, up arrow or the gamepad's first button), along the rocket's up. Higher = faster climb.")]
    public float mainThrust = 1000f;
    [Tooltip("Degrees per second the rocket turns while A / D or an arrow is held, or the stick is all the way to a side.")]
    public float rotationThrust = 200f;
    [Tooltip("Engine sound, played on the rocket's AudioSource while the main engine fires.")]
    public AudioClip mainEngine;
    [Tooltip("Flame under the rocket while the main engine fires.")]
    public ParticleSystem mainEngineParticles;
    [Tooltip("Left side flame: shows while the rocket is turned right (D, right arrow, stick).")]
    public ParticleSystem leftThrusterParticles;
    [Tooltip("Right side flame: shows while the rocket is turned left (A, left arrow, stick).")]
    public ParticleSystem rightThrusterParticles;

    [Tooltip("Read-out (Play): the rocket has fuel. FuelSystem sets it off when the tank is empty and on again on a refill.")]
    public bool canMove;
    [Tooltip("Read-out (Play): the main engine is firing this frame (FuelSystem burns fuel while it is on).")]
    public bool isMoving;

    public static Movement instance;

    private void Awake()
    {
        instance = this;
    }

    RigidbodyConstraints locks;   // (#STRANDED-PLANE1) the prefab's locks, put back after every turn
    bool smooth;                  // (#STRANDED-SMOOTH1)
    float turn;                   // (#STRANDED-SMOOTH1) degrees to turn in the next physics step
    static bool engineWaits, turnWaits;   // (#CHEAT-HELD1) held since the cheat panel, also into the next level

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (StrandedInTheDepthsSettings.RocketDepthLocked)
            rb.constraints |= RigidbodyConstraints.FreezePositionZ;
        locks = rb.constraints;
        audioSource = GetComponent<AudioSource>();
        canMove = true;
        isMoving = false;
    }

    void Update()
    {
        // (#STRANDED-SMOOTH1) Live in Play.
        smooth = StrandedInTheDepthsSettings.SmoothMotionOn;
        RigidbodyInterpolation drawn = smooth ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
        if (rb.interpolation != drawn)
            rb.interpolation = drawn;
        ProcessThrust();
        ProcessRotation();
    }

    public void ProcessThrust()
    {
        // (#STRANDED-MOVE1) Out of fuel the engine stops too, even with Space held (before: the flame and the sound went on).
        engineWaits = ThrustHeld && (engineWaits || StrandedInTheDepthsCheatPanel.BlocksGameInput);
        if (ThrustHeld && canMove && !engineWaits && !MenuButtons.PressStillHeld)
            StartThrusting();
        else
            StopThrusting();
    }

    public void StartThrusting()
    {
        if (UIPause.instance != null && UIPause.instance.isPaused)
        {
            StopThrusting();   // (#STRANDED-PLANE1) the engine sound stops in the pause
            return;
        }
        isMoving = true;
        rb.AddRelativeForce(Vector3.up * mainThrust * Time.deltaTime);
        if (!audioSource.isPlaying)
            audioSource.PlayOneShot(mainEngine);
        if (!mainEngineParticles.isPlaying)
            mainEngineParticles.Play();
    }

    public void StopThrusting()
    {
        isMoving = false;
        audioSource.Stop();
        mainEngineParticles.Stop();
    }

    /// <summary>(#STRANDED-MOVE1) Engine, flames and engine sound off, before the crash or landing sound plays.</summary>
    public void StopAll()
    {
        StopThrusting();
        StopRotation();
        turn = 0f;
    }

    /// <summary>(#STRANDED-FLYKEYS1) The engine: Space, the up arrow or the gamepad's first button.</summary>
    private static bool ThrustHeld
    {
        get { return Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.JoystickButton0) || TouchRocket.Engine; }
    }

    /// <summary>(#STRANDED-FLYKEYS1) How much to turn: 1 = left at full speed, -1 = right, 0 = nothing. A key is always full
    /// speed; the stick turns slower when it is only half pushed (its dead zone is in Project Settings > Input Manager).</summary>
    public static float TurnFrom(bool left, bool right, float stick)
    {
        if (left)
            return 1f;
        if (right)
            return -1f;
        return -Mathf.Clamp(stick, -1f, 1f);
    }

    void ProcessRotation()
    {
        bool blocked = StrandedInTheDepthsCheatPanel.BlocksGameInput;
        float amount = TurnFrom(
            Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || TouchRocket.TurnLeft,
            Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || TouchRocket.TurnRight,
            TouchRocket.StickTurn != 0f ? TouchRocket.StickTurn : Input.GetAxisRaw("Horizontal"));   // (2026-12-28 #TOUCH-STICK1)
        turnWaits = Mathf.Abs(amount) >= 0.5f && (turnWaits || blocked);   // a stick at rest is never exactly at 0
        Turn(blocked || turnWaits ? 0f : amount);
    }

    public void Turn(float amount)
    {
        if (amount > 0f)
            RotateLeft(amount);
        else if (amount < 0f)
            RotateRight(-amount);
        else
            StopRotation();
    }

    private void RotateLeft(float amount)
    {
        ApplyRotation(rotationThrust * amount);
        if (!rightThrusterParticles.isPlaying)
            rightThrusterParticles.Play();
    }

    private void RotateRight(float amount)
    {
        ApplyRotation(-rotationThrust * amount);
        if (!leftThrusterParticles.isPlaying)
            leftThrusterParticles.Play();
    }

    private void StopRotation()
    {
        rightThrusterParticles.Stop();
        leftThrusterParticles.Stop();
    }

    public void ApplyRotation(float rotationThisFrame)
    {
        if (smooth)
        {
            turn += rotationThisFrame * Time.deltaTime;   // FixedUpdate turns it
            return;
        }
        rb.freezeRotation = true;    // freezing rotation so we can manually rotate
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);
        rb.constraints = locks;      // (#STRANDED-PLANE1) the physics take over again, with the prefab's locks (was: none)
    }

    void FixedUpdate()
    {
        if (turn == 0f)
            return;
        rb.freezeRotation = true;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, 0f, turn));
        rb.constraints = locks;
        turn = 0f;
    }
}
