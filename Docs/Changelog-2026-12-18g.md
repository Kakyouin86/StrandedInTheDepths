# Stranded In The Depths: changelog 2026-12-18g, a sound for the typed cheat codes (#CHEAT-SFX1)

### Summary
```
The typed cheat codes (IDKFA, IDDQD) play a sound, chosen in Settings > Cheat Sound out of four soft ones (or Off); Test button in the Settings (#CHEAT-SFX1)
```

### Description
```
CHEAT SOUND (#CHEAT-SFX1). Leo, 2026-12-18: "me gustaria agregar un sfx o varios (enum a seleccionar en settings) para cuando activo un cheat". Only the keyboard cheats (Leo's choice): IDKFA (jump to the next level) and IDDQD (no crash, on and off). The F2 panel stays silent.
StrandedInTheDepthsSettings > Cheat Sound: Off / Secret Chime (default) / Power Up / Sparkle / Soft Confirm. Cheat Volume 0-1 (1 = as the file is). Cheat Sound Clips holds the five files, already set; Restore Defaults keeps them. Live in Play.
The four sounds are new and original, made by Tools/make_cheat_sfx.py (pure synthesis, nothing taken from any game): Assets/SFX & Music/Cheat - <name>.wav, all at -20 dB mean like the game's own soft sounds, short (0.6 to 1 s).
StrandedCheatSound.cs plays it on a hidden 2D AudioSource that lives across scenes, so the IDKFA jump does not cut it.
The Settings Inspector has a "Test the cheat sound" button (Play only, any scene) to hear the one chosen.
Files: StrandedInTheDepthsSettings.cs and its asset, StrandedCheatSound.cs (new), CheatJumpingLevels.cs, CheatDisableCollisions.cs, Editor/StrandedInTheDepthsSettingsEditor.cs, Tools/make_cheat_sfx.py (new), the four .wav (new).
```

### If something fails
- Checked: compiles with Unity 2020.3.49f1's compiler, 0 errors. **Not played yet.**
- To test: Play, Settings > Test the cheat sound with each of the four, pick one. In a level type IDKFA (sound + jump) and IDDQD twice (sound on and off).
- No sound: Cheat Sound is Off, or its slot in Cheat Sound Clips is empty (drag the "Cheat - ..." file back).
- To undo: Cheat Sound = Off (the old behaviour), or revert the files above.
