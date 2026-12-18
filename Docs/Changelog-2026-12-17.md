# Stranded In The Depths: changelog 2026-12-17, revision: bugs, diagnostics, F2 cheat panel, settings, infotips, shared tools, intro, scenes, Not Used (#STRANDED-*)

### Summary
```
Revision: a crash in Level 01 no longer resets the run, pause errors fixed, fuel icon works (#STRANDED-PREFS1, #STRANDED-PAUSE1, #STRANDED-FUEL1); diagnostics in the log; F2 cheat panel and settings; infotips; shared tools; intro like the other games; scenes numbered; unused assets to Not Used
```

### Description
```
RUN (#STRANDED-PREFS1). PlayerPrefs.DeleteAll() ran on every load of Level 01: a crash there reset deaths and time, and Unity's own saved values (window size, full screen) were wiped by it and by Start. Now only the run's keys are reset, once, on a new game.
PAUSE (#STRANDED-PAUSE1, #STRANDED-MUSIC1). Restart and Main Menu threw errors after a crash in Level 01 and from Level 05 on (destroyed or missing keeper / music). Fixed; Esc that closes the cheat panel no longer pauses.
FUEL (#STRANDED-FUEL1). The fuel icon always looked full (0-100 into a 0-1 fill). It shows the share of the tank now.
ENGINE (#STRANDED-MOVE1). No more "Is moving" log line every frame; the engine, flames and sound stop when out of fuel, on a crash and on landing.
LEVEL (#STRANDED-CRASH1, #STRANDED-TIME1). Final Score filled once (it read 20 values every frame); No crash still lets the landing finish the level; times with a dot on every computer ("1:05.23").
LEVEL FADE (#STRANDED-FADE1). The fade from black of every level stopped at 10%: the levels stayed a little dark. Now Settings > Levels > Level Darkness (slider, 0 = none, the default; 0.1 = as in v2.0), live in Play, with a "Test the fade" button under the settings. The fade to black goes to full black.
WEB (#STRANDED-WEB1). The web build used Unity's Default template (a fixed box with Unity's bar, cut on itch.io): now the Itch Embed template, as in the other games; the game fills the itch frame.
CONTROLS SCREEN (#STRANDED-ANYKEY1). One load only (a click loaded twice); a dead click entry on its button removed.
ROCKET (#STRANDED-ROCKET-ANIM1). Its Animator pointed at a controller that never existed: reference cleared (no code used it).
SCENES (#STRANDED-SCENES1). 00 - Osaka Studios ... 11 - Final Score, as in the other games; the game still says "Level 01" (names read with or without the number).
INTRO (#OSAKA-INTRO2). The same intro as the other games: logo 1920x1080, fade to black on a skip, the "Yooo" fades with it, logo imported at 4096.
DIAGNOSTICS (#STRANDED-DIAG1). The shared [Diag] lines in the Console and the Player.log, plus the game's: level start, every crash (what was hit, deaths, run time), landing, out of fuel, refills, run reset, Final Score, pause, cheats.
CHEATS (#STRANDED-CHEATS1). F2 in every build: next level, restart, finish level, no crash, infinite fuel, refuel, reset run, game speed, hide UI, go to scene. IDKFA and IDDQD still work (Settings > Typed Cheat Codes).
SETTINGS (#STRANDED-SETTINGS1). Cheat panel On / Off and key, Typed Cheat Codes, Osaka Studios Skip; QA cheats in the Inspector.
INFOTIPS (#STRANDED-TIPS1). Every field of the game's scripts has its infotip and every script its summary.
TOOLS (#STRANDED-TOOLS1). The shared checkers and tool windows and the Tools/ audit scripts, the same files as in the other games.
FONTS (#STRANDED-FONT1). Five unused fonts with this game's own GUIDs or names now match the shared set.
NOT USED (#STRANDED-NOTUSED1). 240 files the build does not use renamed "(Not Used)" or moved to Not Used folders; 4 unused scripts to Scripts/Not Used; Logo 01 to Marketing/Logos (Logo 02, the game's icon, stays in Assets and is copied there). Nothing deleted.
Git: local tags v2.0-itch (the itch.io version) and pre-revision-2026-12-17.
```

- **Files:** the game's scripts (rewritten with infotips: Movement, CollisionHandler, FuelSystem, Fuel, Timer, SceneMan, UIController, UIPause, MainMenu, ChangebtwScenes, DestroyPrefs, Music, Music05, QuitApp, Oscillator, the two cheat codes, OsakaStudios, StrandedInTheDepthsSettings); new: `StrandedScenes.cs`, `StrandedInTheDepthsCheatPanel.cs`, `Editor/StrandedInTheDepthsSettingsEditor.cs`, `SharedToolsProjectRuntime.cs`; the shared tools and `Diagnostics/` (identical in every project); `Tools/` (audits); the 13 scenes (renamed; `00 - Osaka Studios` replaced; `02 - PreLoad` one click entry); `Player Rocket.prefab` (one line); `ProjectSettings/EditorBuildSettings.asset` (scene paths); fonts in `Assets/Fonts/Not Used`; the moved assets.
- **Checked:** see `Revision-Stranded-2026-12-17.md`, section 7 (compile, every checker on a copy, a Play test through the whole game with 0 errors).
- **To undo:** `git show pre-revision-2026-12-17:<path>` for a file; one switch at a time: Settings > Cheat panel = Off, Typed Cheat Codes = Off, Tools > Diagnostics off.

### To test (Leo)
The list is in `Revision-Stranded-2026-12-17.md`, section 8.

### Added 2026-12-18 (not in the text above)
- **#SCREEN-SHAPE1** (another session, 2026-12-18 about 00:20): `Assets/Scripts/GameScreenShape.cs` (the same file, byte for byte, in every small game) keeps the picture 16:9 on any screen, black bars instead of cut sides. Settings > **Screen**: Keep 16x9 Picture / **Exact 16x9** (default: the menus and backgrounds are 16:9 pictures) / Fill Screen (as before). Read through `SharedToolsProjectRuntime.ScreenShape`. Also in `ProjectSettings`: default window 1920 x 1080 (was 1024 x 768) and Force Single Instance on. Compiled and checked later on 2026-12-18 (Play test and before/after screenshots): see `Changelog-2026-12-18.md` and `Revision-Screen-Shape-2026-12-18.md`. If it fails: Settings > Screen = Fill Screen.
- **#XNAME-CLEAN3** The docs no longer name other games ("the other games", "the pillar games").
- **#STRANDED-ICON1** The game's icon (Player Settings > Default Icon) is `Stranded In The Depths - Logo 02.png`. The Not Used cleanup had moved it to `Marketing/Logos`, so a build would have come out with Unity's icon. Put back in `Assets` (same file, same GUID); the copy in `Marketing/Logos` stays.
