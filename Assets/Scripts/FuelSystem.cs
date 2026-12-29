using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The rocket's fuel: it burns while the main engine fires; at 0 the rocket cannot fire any more and falls (heavier, no
/// air drag). The launch pad ("Friendly") fills the tank, a fuel can ("Fuel" trigger) adds 30 and disappears. The HUD
/// shows it on the slider, the "Fuel left" text and the fuel icon (an Image that fills up). On the Player Rocket prefab.
/// (2026-12-17 #STRANDED-FUEL1) The fuel icon always looked full: it was moved toward the fuel in percent (0 to 100) but
/// an Image fills from 0 to 1, so anything above 1% was full. It now shows the share of the tank, moving smoothly
/// (Speed Gauge), every frame. The Rigidbody is looked up once. Out of fuel and refills go to the diagnostics log.
/// The cheat panel's Infinite fuel stops the burning; Refuel fills the tank.
/// </summary>
public class FuelSystem : MonoBehaviour
{
    [Tooltip("Fuel at the start of the level (capped at Max Fuel). Read-out in Play: the fuel left now.")]
    public float startFuel;
    [Tooltip("A full tank. The launch pad fills it to this.")]
    public float maxFuel = 100f;
    [Tooltip("Fuel burnt per second while the main engine fires.")]
    public float fuelConsumptionRate;
    [Tooltip("Fuel added by a fuel can.")]
    public float fuelCanAmount = 30f;
    [Tooltip("HUD slider that shows the fuel left.")]
    public Slider fuelIndicatorSld;
    [Tooltip("HUD text that shows the fuel left (\"Fuel left: 80%\", \"Out of fuel!\").")]
    public Text fuelIndicatorTxt;

    [Tooltip("How fast the fuel icon follows the fuel: higher = it catches up sooner (1 = about a second).")]
    public float speedGauge;
    [Tooltip("HUD fuel icon: an Image of type Filled; it shows the share of the tank that is left.")]
    public Image visualFuelGauge;

    Rigidbody rb;
    bool emptyLogged;
    float gauge;   // what the fuel icon shows, 0 to 1

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // cap the fuel
        if (startFuel > maxFuel)
            startFuel = maxFuel;
        if (fuelIndicatorSld != null)
            fuelIndicatorSld.maxValue = maxFuel;
        if (visualFuelGauge != null)
            visualFuelGauge.fillAmount = gauge = Share();   // (#STRANDED-FUEL1) right from the start (the prefab says 0)
        UpdateUI();
    }

    void Update()
    {
        if (CollisionHandler.instance == null || !CollisionHandler.instance.isTransitioning)
        {
            if (Movement.instance != null && Movement.instance.isMoving && !StrandedInTheDepthsCheatPanel.InfiniteFuel)
            {
                startFuel -= Time.deltaTime * fuelConsumptionRate;
                UpdateUI();
            }

            if (startFuel <= 0.0f)
            {
                SetEngine(false);
                if (!emptyLogged)
                {
                    emptyLogged = true;
                    StrandedVibration.OutOfFuel();   // (2026-12-25 #VIBRATE1)
                    GameDiagnostics.Event("Fuel", "Out of fuel in " + StrandedScenes.Current, this);
                }
            }
        }

        // (#STRANDED-FUEL1) The icon moves toward the share of the tank every frame, so it settles after a refill too.
        // (2026-12-28 #HUD-RATE1) On a phone it is drawn only when it moved enough to be seen: each change draws the whole HUD again.
        gauge = Mathf.Lerp(gauge, Share(), Time.deltaTime * speedGauge);
        if (visualFuelGauge != null && (!TouchRocket.OnPhoneOrTablet || Mathf.Abs(visualFuelGauge.fillAmount - gauge) >= 0.004f))
            visualFuelGauge.fillAmount = gauge;
    }

    float Share()
    {
        return maxFuel > 0f ? Mathf.Clamp01(startFuel / maxFuel) : 0f;
    }

    /// <summary>On: the rocket can fire, normal weight and air drag. Off: out of fuel, it falls.</summary>
    void SetEngine(bool on)
    {
        if (Movement.instance != null)
            Movement.instance.canMove = on;
        if (rb == null)
            rb = GetComponent<Rigidbody>();
        rb.mass = on ? 1f : 10f;
        rb.drag = on ? 5f : 0f;
    }

    /// <summary>A full tank now, as the launch pad does (the cheat panel's Refuel).</summary>
    public void Refuel()
    {
        startFuel = maxFuel;
        emptyLogged = false;
        SetEngine(true);
        UpdateUI();
    }

    // PICK UP: the launch pad fills the tank
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Friendly")
        {
            bool wasLow = startFuel < maxFuel;
            Refuel();
            if (wasLow)
                GameDiagnostics.Event("Fuel", "Tank filled on the launch pad", this);
        }
    }

    // (2026-12-18 #STRANDED-PADFUEL1) The launch pad only filled the tank when the touch began: out of fuel and upside down on
    // the pad (Space pushes into it, A / D still turn) the rocket stayed there for good, the pad never crashes it. With
    // Settings > Levels > Launch Pad Refuel = While Touching (default) the tank keeps filling while it rests on the pad.
    void OnCollisionStay(Collision other)
    {
        if (startFuel < maxFuel && other.gameObject.tag == "Friendly" && StrandedInTheDepthsSettings.PadRefuelsWhileTouching)
            Refuel();
    }

    // PICK UP: a fuel can adds Fuel Can Amount
    private void OnTriggerEnter(Collider other)
    {
        // (2026-12-18 #STRANDED-FUELCAN1) The rocket has 5 colliders and each one that entered the can in the same frame got
        // its own call before the can was gone (Destroy waits for the end of the frame): one can gave +60 to +150. The can's
        // collider goes off at the first one.
        if (other.gameObject.tag == "Fuel" && other.enabled)
        {
            other.enabled = false;
            Destroy(other.gameObject);
            StrandedVibration.FuelCan();   // (2026-12-25 #VIBRATE1)
            startFuel = Mathf.Min(startFuel + fuelCanAmount, maxFuel);
            emptyLogged = false;
            SetEngine(true);
            UpdateUI();
            GameDiagnostics.Event("Fuel", "Fuel can: " + startFuel.ToString("0") + "%", this);
        }
    }

    void UpdateUI()
    {
        // if there is no fuel inform the user
        if (startFuel <= 0)
            startFuel = 0;
        if (fuelIndicatorSld != null)
            if (startFuel <= 0f || !TouchRocket.OnPhoneOrTablet || Mathf.Abs(fuelIndicatorSld.value - startFuel) >= maxFuel * 0.004f)   // (#HUD-RATE1)
                fuelIndicatorSld.value = startFuel;
        if (fuelIndicatorTxt != null)
            fuelIndicatorTxt.text = startFuel <= 0 ? "Out of fuel!" : "Fuel left: " + startFuel.ToString("0") + "%";
    }
}
