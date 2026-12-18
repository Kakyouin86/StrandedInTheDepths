using UnityEngine;

/// <summary>
/// The rocket's controls: Space fires the main engine (a push along the rocket's up), A / D turn it left / right. The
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
/// </summary>
public class Movement : MonoBehaviour
{
    Rigidbody rb;
    AudioSource audioSource;

    [Tooltip("Push of the main engine (Space), along the rocket's up. Higher = faster climb.")]
    public float mainThrust = 1000f;
    [Tooltip("Degrees per second the rocket turns while A or D is held.")]
    public float rotationThrust = 200f;
    [Tooltip("Engine sound, played on the rocket's AudioSource while Space is held.")]
    public AudioClip mainEngine;
    [Tooltip("Flame under the rocket while Space is held.")]
    public ParticleSystem mainEngineParticles;
    [Tooltip("Left side flame: shows while D turns the rocket right.")]
    public ParticleSystem leftThrusterParticles;
    [Tooltip("Right side flame: shows while A turns the rocket left.")]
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
        ProcessThrust();
        ProcessRotation();
    }

    public void ProcessThrust()
    {
        // (#STRANDED-MOVE1) Out of fuel the engine stops too, even with Space held (before: the flame and the sound went on).
        if (Input.GetKey(KeyCode.Space) && canMove)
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
    }

    void ProcessRotation()
    {
        if (Input.GetKey(KeyCode.A))
            RotateLeft();
        else if (Input.GetKey(KeyCode.D))
            RotateRight();
        else
            StopRotation();
    }

    private void RotateLeft()
    {
        ApplyRotation(rotationThrust);
        if (!rightThrusterParticles.isPlaying)
            rightThrusterParticles.Play();
    }

    private void RotateRight()
    {
        ApplyRotation(-rotationThrust);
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
        rb.freezeRotation = true;    // freezing rotation so we can manually rotate
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);
        rb.constraints = locks;      // (#STRANDED-PLANE1) the physics take over again, with the prefab's locks (was: none)
    }
}
