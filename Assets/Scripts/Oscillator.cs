using UnityEngine;

/// <summary>
/// Moves an obstacle back and forth forever: from where it starts to start + Movement Vector and back, once every Period
/// seconds (a smooth sine). Used by the moving obstacles of the levels.
/// </summary>
public class Oscillator : MonoBehaviour
{
    [Tooltip("Read-out (Play): where the obstacle started (set when the level starts).")]
    public Vector3 startingPosition;
    [Tooltip("How far it goes from where it starts, in world units (x, y, z). The obstacle moves between start and start + this.")]
    public Vector3 movementVector;
    [Tooltip("Read-out (Play): where it is on the way, 0 = at the start, 1 = at the far end.")]
    [SerializeField] [Range(0, 1)] float movementFactor;
    [Tooltip("Seconds for a full trip there and back. 0 = it does not move.")]
    public float period = 2.0f;

    void Start()
    {
        startingPosition = transform.position;
    }

    void Update()
    {
        if (period <= Mathf.Epsilon)
            return;

        float cycles = Time.time / period;              // continually growing over time
        const float tau = Mathf.PI * 2;                 // constant value of 6.283
        float rawSinWave = Mathf.Sin(cycles * tau);     // going from -1 to 1
        movementFactor = (rawSinWave + 1f) / 2f;        // recalculated to go from 0 to 1 so it's cleaner

        Vector3 offset = movementVector * movementFactor;
        transform.position = startingPosition + offset;
    }
}
