using UnityEngine;

/// <summary>
/// The typed code I D K F A during a level: the next level loads 2 seconds later (this level's time is not saved). On the
/// Player Rocket prefab. The cheat panel (F2) has the same as Next level.
/// (2026-12-17 #STRANDED-CHEATS1) Works only while StrandedInTheDepthsSettings > Typed Cheat Codes is On (default, as in
/// v2.0); not while the cheat panel is open; once per level (typed twice it skipped two levels); logged as [Cheats].
/// (2026-12-18 #CHEAT-SFX1) Plays Settings > Cheat Sound when it works.
/// </summary>
public class CheatJumpingLevels : MonoBehaviour
{
    private static readonly KeyCode[] Code = { KeyCode.I, KeyCode.D, KeyCode.K, KeyCode.F, KeyCode.A };
    private int index;
    private bool used;

    void Update()
    {
        if (used || !StrandedInTheDepthsSettings.TypedCheatCodesOn || StrandedInTheDepthsCheatPanel.BlocksGameInput || !Input.anyKeyDown)
            return;
        // The next key of the code moves on; any other key starts the code again.
        index = Input.GetKeyDown(Code[index]) ? index + 1 : (Input.GetKeyDown(Code[0]) ? 1 : 0);
        if (index < Code.Length)
            return;
        index = 0;
        used = true;
        Debug.Log("[Cheats] Typed code IDKFA: next level in 2 seconds.");
        GameDiagnostics.Event("Cheats", "Typed code IDKFA: next level in 2 seconds", this);
        StrandedCheatSound.Play();   // (2026-12-18 #CHEAT-SFX1) Settings > Cheat Sound
        GetComponent<SceneMan>().Invoke("LoadNextLevel", 2f);
    }
}
