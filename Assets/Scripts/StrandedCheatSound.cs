using UnityEngine;

/// <summary>
/// (2026-12-18 #CHEAT-SFX1) Plays the cheat sound chosen in StrandedInTheDepthsSettings > Cheat Sound when a typed cheat
/// code works (CheatJumpingLevels, CheatDisableCollisions). Nothing to put in a scene: the first sound makes one hidden 2D
/// AudioSource that lives across scenes. Off (or an empty slot) = silent. The F2 panel does not use it (Leo's choice).
/// </summary>
public static class StrandedCheatSound
{
    private static AudioSource source;

    /// <summary>Plays the chosen sound at the chosen volume; does nothing when Cheat Sound is Off.</summary>
    public static void Play()
    {
        AudioClip clip = StrandedInTheDepthsSettings.CheatSoundClip;
        if (clip == null)
            return;
        if (source == null)
        {
            GameObject go = new GameObject("Cheat Sound");
            go.hideFlags = HideFlags.HideInHierarchy;
            Object.DontDestroyOnLoad(go);
            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;           // 2D: the same wherever the camera is
            source.ignoreListenerPause = true;  // heard even if the game pauses the listener
        }
        source.PlayOneShot(clip, StrandedInTheDepthsSettings.CheatVolume);
    }
}
