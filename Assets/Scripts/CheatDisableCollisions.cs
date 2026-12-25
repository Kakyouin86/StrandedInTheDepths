using UnityEngine;

/// <summary>
/// The typed code I D D Q D during a level: No crash on / off (walls and obstacles do nothing; the landing pad still
/// finishes the level). On the Player Rocket prefab. The same switch as the cheat panel's No crash (F2).
/// (2026-12-17 #STRANDED-CHEATS1) Works only while StrandedInTheDepthsSettings > Typed Cheat Codes is On (default, as in
/// v2.0); not while the cheat panel is open; lasts the whole Play (before: until the next scene), and no longer stops
/// the landing pad from finishing the level; logged as [Cheats].
/// (2026-12-18 #CHEAT-SFX1) Plays Settings > Cheat Sound, on and off alike.
/// </summary>
public class CheatDisableCollisions : MonoBehaviour
{
    private static readonly KeyCode[] Code = { KeyCode.I, KeyCode.D, KeyCode.D, KeyCode.Q, KeyCode.D };
    private int index;

    void Update()
    {
        if (!StrandedInTheDepthsSettings.TypedCheatCodesOn || StrandedInTheDepthsCheatPanel.BlocksGameInput || !Input.anyKeyDown)
            return;
        // The next key of the code moves on; any other key starts the code again.
        index = Input.GetKeyDown(Code[index]) ? index + 1 : (Input.GetKeyDown(Code[0]) ? 1 : 0);
        if (index < Code.Length)
            return;
        index = 0;
        StrandedInTheDepthsCheatPanel.ToggleNoCrash("typed code IDDQD");
        StrandedCheatSound.Play();   // (2026-12-18 #CHEAT-SFX1) Settings > Cheat Sound, on and off alike
    }
}
