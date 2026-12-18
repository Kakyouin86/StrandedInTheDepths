using UnityEngine;

/// <summary>
/// An older fuel counter, kept switched OFF on the Player Rocket prefab: FuelSystem is the one the game uses (it drives
/// the HUD). Disabled, its Update never runs; Unity still calls OnCollisionEnter on a disabled component, which only
/// refills this unused counter.
/// (2026-12-17 #STRANDED-LOG1) Its "Fuel refill" log line removed (it was written by the disabled copy).
/// </summary>
public class Fuel : MonoBehaviour
{
    [Header("Info")]
    [Tooltip("Read-out (Play): fuel left. Unused: this component is off on the rocket.")]
    public float current = 10f;

    [Header("Settings")]
    [Tooltip("A full tank. Unused: this component is off on the rocket.")]
    public float max = 10f;
    [Tooltip("Fuel burnt per second while the engine fires. Unused: this component is off on the rocket.")]
    public float burnRate = 1f;

    void Update()
    {
        if (Movement.instance == null)
            return;
        if (Movement.instance.isMoving == true)
        {
            current -= burnRate * Time.deltaTime;
        }
        if (current <= 0f)
        {
            Movement.instance.canMove = false;
            Movement.instance.gameObject.GetComponent<Rigidbody>().mass = 10;
            Movement.instance.gameObject.GetComponent<Rigidbody>().drag = 0;
        }
    }

    public void Refuel()
    {
        current = max;
    }

    void OnCollisionEnter(UnityEngine.Collision collision)
    {
        if (collision.gameObject.tag == "Fuel")
            current = max;
    }
}
