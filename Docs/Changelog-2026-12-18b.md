# Stranded In The Depths: changelog 2026-12-18b, review of the 12-17/12-18 revision (#STRANDED-PLANE1, #STRANDED-MUSIC2, #STRANDED-CHEATS2, #STRANDED-SCORE1)

### Summary
```
Review of the revision: the rocket stays on its play plane (#STRANDED-PLANE1), music right after cheat jumps (#STRANDED-MUSIC2), a cheat jump from the pause no longer freezes the level (#STRANDED-CHEATS2), Final Score with no negative times (#STRANDED-SCORE1)
```

### Description
```
ROCKET ON ITS PLANE (#STRANDED-PLANE1). Movement.ApplyRotation set freezeRotation = false after every turn, and that clears all three rotation locks, also the X and Y locks the Player Rocket prefab sets (Constraints 48). After the first A / D, a hit could tip the rocket out of the flat play plane and push it deeper or nearer, behind the cave walls, where the out-of-level check (#STRANDED-ESCAPE1, x / y only) does not see it. Turning now puts the prefab's locks back. New Settings > Levels > Rocket Depth: Locked (default) = the rocket keeps its starting depth; Free = as in v2.0. The engine sound also stops while paused (Space held kept it playing).
MUSIC (#STRANDED-MUSIC2). Each track only went away on one named scene. With the cheat panel's Go to scene, Level 06 -> Level 02 played both tracks, Level 01 -> Level 06 kept the first one. Music now lives only in Level 01-04 and Music05 only in Level 05-07; any other scene removes it. (A jump straight into Level 06 or 07 has no music: Music05 is only placed in Level 05.)
CHEAT JUMP FROM THE PAUSE (#STRANDED-CHEATS2). Esc, F2, Go to scene: the new level opened with time stopped and its pause menu closed, so nothing moved until Esc twice. Going to a scene now ends the pause and runs time at the speed picked in the panel.
FINAL SCORE (#STRANDED-SCORE1). A level skipped with a cheat has no saved time: it shows "-" (before: a negative time). The deaths count falls back to 0 (before: the run time).
Settings: the logo-skip summary comment sat on the screen-shape property; moved back to its own.
```

### If something fails
- The rocket feels different when turning: Settings > Levels > Rocket Depth = Free. If it still does, `Movement.ApplyRotation` (#STRANDED-PLANE1) is the only change in the controls: put back `rb.freezeRotation = false;` instead of `rb.constraints = locks;`.
- Music missing in a level: `Music.InRange` / `Music05.InRange` list the levels of each track by name (without the scene number).
