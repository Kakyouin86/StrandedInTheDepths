# Stranded In The Depths: revision 2026-12-17 (bugs, diagnostics, cheats, settings, tools, scenes)

Leo, 2026-12-17: update the old games. "Revisar bugs, escapes, posibles problemas de codeo. Infotips en los codigos. Migrar todas las tools que apliquen. DIAGNOSTICOS!!! guardar todo en los log. Despues revisar los Not Used y missing y animaciones rotas", "f2, settings, cheats! Eso tambien", plus (for the first game of the three) the intro like the other games' and scenes renamed like the other games. This is the second of the three old games.

**Before touching anything:** two local git tags (not pushed): `v2.0-itch` = the version on itch.io (`8e13c49`), `pre-revision-2026-12-17` = the repo just before this revision (`2ad4d69`). To see or take back any file as it was: `git show pre-revision-2026-12-17:<path>` (with the old name for a renamed scene, e.g. `"Assets/Scenes/Level 01.unity"`).

## 1. Bugs found and fixed

| # | What was wrong | Done | If it fails |
|---|---|---|---|
| #STRANDED-PREFS1 | **A crash in Level 01 wiped the run.** `DestroyPrefs` called `PlayerPrefs.DeleteAll()` on every load of Level 01, before checking whether one was already there: a crash in Level 01 reset the deaths to 0 and the time to 0. `DeleteAll` also wiped Unity's own saved values (window size, full screen), and so did Start in the main menu. | New `StrandedRun.Reset` (in `StrandedScenes.cs`): deletes only the run's own keys (time, deaths, the level times, current level). Only the first keeper resets; a copy that finds one already there goes away at once. Main Menu > Start uses the same reset. Play test: a crash in Level 01 now counts (deaths 1, the time goes on), and Unity's full-screen key survives a new game. | `git show pre-revision-2026-12-17:Assets/Scripts/DestroyPrefs.cs` (and `MainMenu.cs`) |
| #STRANDED-PAUSE1 | **Pause > Restart Level and Main Menu threw errors**: after a crash in Level 01 (the keeper's `instance` was the destroyed copy) and from Level 05 on (the level music object no longer exists there). Esc that closed the cheat panel also paused. | Every object checked before use; `instance` never points at a destroyed copy (keeper and both musics). Esc meant for the cheat panel is not a pause. Pause, resume, restart and main menu go to the log. Play test: Main Menu from the pause in Level 05, no error. | `git show pre-revision-2026-12-17:Assets/Scripts/UIPause.cs` |
| #STRANDED-MUSIC1 | Same root as above in `Music` / `Music05`: the duplicate made itself `instance` before destroying itself; both asked every frame which scene was open. | The duplicate goes away first; the scene is checked once when it loads (Music ends at Level 05 or the main menu, Music05 at Credits or the main menu). Play test: Level 05 restarted, still one Music05. | `git show pre-revision-2026-12-17:Assets/Scripts/Music.cs` |
| #STRANDED-FUEL1 | **The fuel icon always looked full.** The gauge moved toward the fuel in percent (0 to 100) but an Image fills from 0 to 1: anything above 1% was full. | The icon shows the share of the tank (fuel / max), smooth (Speed Gauge), from the first frame. Refuel amount of a fuel can is now a field (30, as before). Out of fuel, launch pad and fuel cans go to the log. Play test: half a tank, the icon goes down to about half. | `git show pre-revision-2026-12-17:Assets/Scripts/FuelSystem.cs` |
| #STRANDED-MOVE1 | "Is moving" / "Is not moving" written to the log **every frame** (thousands of lines a minute in the Player.log). Out of fuel with Space held, the flame and the engine sound went on while the rocket fell. The engine also went on for the 2 seconds after a crash or a landing. | No per-frame lines. Out of fuel the engine stops too. `StopAll` (engine, flames, sound) on crash and landing. | `git show pre-revision-2026-12-17:Assets/Scripts/Movement.cs` |
| #STRANDED-CRASH1 | The Final Score read 20 saved values every frame, and every level asked every frame whether it was the Final Score. With the typed No-crash code (IDDQD) the landing pad did not count either: the level could not be finished. Times written with the computer's decimal sign ("12,34" in Spanish). Plain `Debug.Log` lines. | The Final Score is filled once when it opens (same numbers). No crash skips only crashes: the landing pad still finishes the level. Times with a dot on every computer. Level start, crash (what was hit, death count, run time) and finish go to the log. The old debug keys of v2.0 (L, C), already off, were removed. | `git show pre-revision-2026-12-17:Assets/Scripts/CollisionHandler.cs` |
| #STRANDED-TIME1 | The HUD time read "1:5.23" (no leading zero) and "1:5,23" on a computer set to Spanish. | `m:ss.cc` with a dot: "1:05.23". | — |
| #STRANDED-ANYKEY1 | Controls screen (PreLoad): a click pressed the button AND counted as a key, so the next scene was asked for twice, and every further key asked again while it loaded. The cheat key changed the scene too. | One load only; the cheat key and presses on the open panel do not count. The button also had a dead click entry (pointing at a script that no longer exists): removed, the button now has none, as its neighbour (the "any key" script does the work). | `git show pre-revision-2026-12-17:"Assets/Scenes/PreLoad.unity"` |
| #STRANDED-SCENES1 | Scene names without their build number; `SceneMan` could load twice (the landing and the typed code together). | Scenes renamed as in the other games: `00 - Osaka Studios`, `01 - Main Menu`, `02 - PreLoad`, `03 - Level 01` … `09 - Level 07`, `10 - Credits`, `11 - Final Score`; the old test level `Level XX` is `Level XX (Not Used)` (not in the build). Same GUIDs, `.meta` moved with them; Build Settings follow. The game still speaks of "Level 01": `StrandedScenes` reads every scene name with or without its number, so the names typed in the scenes and prefabs, the HUD's level name and the saved level times did not change. One load only in `SceneMan`. | Rename back (with the `.meta`) and fix Build Settings. |
| #OSAKA-INTRO2 | The intro was not like the other games' (logo bigger than the screen on a canvas that cut the sides; a skip cut to the menu at once). | `00 - Osaka Studios` is now the same scene as in the other games: logo 1920x1080, canvas Expand, a skip fades to black in half a second, the "Yooo" fades with the picture. Next Scene = `01 - Main Menu`. The logo picture is imported at 4096 (it was blurry at 2048). Skip choice in the settings (#OSAKA-SKIP3, default as before: key, button or click). | `git show pre-revision-2026-12-17:"Assets/Scenes/Osaka Studios.unity"` |
| #STRANDED-ROCKET-ANIM1 | The Player Rocket's Animator pointed at a controller that was never in the repo (a dead reference in every level; found by the Missing Reference Checker). No code uses that Animator. | Reference cleared (`{fileID: 0}`): it does nothing either way. | `git show` the prefab line back. |
| #STRANDED-FADE1 | Every level opens with a fade from black that stopped at 10% (alpha < 0.1): the levels stayed a little dark. The fade to black before the next level stopped at 90%. Leo: "a 0! ... mejor pone un slider, asi veo bien ... y un boton de test". | New slider **Settings > Levels > Level Darkness** (0 to 1, default 0 = no darkness; 0.1 = as in v2.0). The fade from black ends there, and after it the black follows the slider live in Play. Below the settings, **Test the fade** (Play, in a level) plays the fade from black again. The fade to black goes to full black. Tested in the copy: the fade ends at 0 in about 0.7 s; slider 0.3 / 0.1 change the level at once; Test the fade goes 1 → 0.1; the end of level stays fully black. | Settings > Level Darkness = 0.1 brings back v2.0's look. |
| #STRANDED-WEB1 | The web build used Unity's **Default** template: a fixed 960x600 box with Unity's bar under it, which comes out cut on itch.io. | `Assets/WebGLTemplates/Itch Embed` (the same files as in the other games: the game fills the itch frame, no Unity bar) and Player Settings > WebGL > WebGL Template = **Itch Embed**. The next web build uses it; on the itch page set the frame to 960x600. | Player Settings > WebGL > Resolution and Presentation > WebGL Template = Default. |
| #STRANDED-LOG1 | `Fuel.cs` (a disabled copy on the fuel can prefab) wrote "Fuel refill" lines. | Line removed, null-safe. | — |
| #STRANDED-ESCAPE1 | **Levels 06 and 07: the rocket could fly out of the level** near the landing pad and fall for good (no floor under the openings; see "Ways out of the level" below). | Leaving the level is a crash (one death, the level again): out of everything the camera can ever show (the camera's centre stays inside the level's *World Boundaries* shape, the camera shows half a screen around it) plus **Settings > Levels > Out Of Level Margin** (2, the whole rocket out of sight). No scene changed; the shape is read from the level's CinemachineConfiner. Play test, all 7 levels: no crash on the launch pad nor 3 and 5 units over the landing pad; flying out (up, and to the left in Level 06) crashes just out of sight; 0 errors. | Settings > Levels > **Out Of Level** = Nothing (as v2.0). |
| #STRANDED-QUIT1 | Main Menu > Quit did nothing in the Editor. | Stops Play in the Editor (as in the other games). In the web build it still does nothing (the browser does not let a page close itself; the same in every game). | — |

**Performance** (all fixed above): the per-frame log lines of `Movement` (the biggest: a line every frame in the Player.log), the Final Score reading 20 saved values every frame and every level asking every frame whether it was the Final Score (#STRANDED-CRASH1), the keeper and both musics asking every frame which scene was open (#STRANDED-PREFS1, #STRANDED-MUSIC1), `FuelSystem` looking up the Rigidbody every frame (#STRANDED-FUEL1), the main menu removing the music every frame. Nothing else runs every frame but the timer, the fuel and the controls.

**Ways out of the level ("escapes"):** corrected on 2026-12-18. The first version of this line said the *World Boundaries* object of each level kept the rocket in: **wrong**. It is a 2D trigger shape that only limits the camera (the level's CinemachineConfiner); the rocket (3D physics) goes through it. Measured in Play on a copy (72 directions from the rocket's start and from the landing pad, the rocket's size): Levels 01 to 05 are closed; **Level 06** is open to the left of the landing pad and **Level 07** is open above and at the sides of its pad (the pad is outside, at the top), with no floor under either opening: the rocket flew out and fell for good (only Pause > Restart Level got out of it). Fixed: #STRANDED-ESCAPE1 below.

**Checked and not changed** (they work; changing them would change the game):

- The run time is cumulative: each level's saved time is the run time when it was finished; the Final Score shows each level as the difference (as in v2.0).
- Scene Defaults Checker: the differences found (rocket thrust 100 vs 200, fuel 100 / 10, obstacle movement, scene names) are per-scene values chosen for the game, not mistakes.

## 2. Diagnostics (#STRANDED-DIAG1)

The shared diagnostics (`Assets/Scripts/Diagnostics/GameDiagnostics.cs` + `GameDiagnosticsSettings.cs`, the same files as in the other games): they create themselves in Play, nothing to put in a scene. Everything goes to the Console and the log as `[Diag]` lines: start (game version, Unity, Editor / build, platform, screen, quality), scenes loaded, timeScale changes, focus lost / back, screen changes, slow frames, every error with its context (repeated ones counted), and a summary when Play stops or the game closes.

The game's own lines (`GameDiagnostics.Event`):

- `[Level] Level 0N started (run time, deaths)`, `[Level] Crash on '<object>' in Level 0N: death N, run time …`, `[Level] Level 0N finished: run time …, deaths N`.
- `[Fuel] Out of fuel in Level 0N`, launch pad refills, fuel cans.
- `[Run] Reset (new game / cheat)`, `[Run] Final Score: total … s, deaths N`.
- `[Pause] …` (pause, resume, restart, main menu), `[Menu] …`, `[Logo] Skipped`.
- `[Cheats] …` for every cheat and typed code.

Tools > Diagnostics turns it on / off (on by default); Tools > Diagnostics Settings chooses what is written. Where the log is: README, "Diagnostics".

## 3. Cheat panel F2 + settings (#STRANDED-CHEATS1, #STRANDED-SETTINGS1)

`StrandedInTheDepthsCheatPanel.cs`: the same panel, look and behaviour as the other games' (top left, dark, yellow titles, green ON switches, hover explanation, scene list on the right, F2 / Esc / click outside closes it, every build, release too). It spawns itself. The game's cheats:

| Section | Buttons |
|---|---|
| Level | Next level, Restart, Finish level (as a landing: the time is saved) |
| Rocket | No crash (on / off; crashes do nothing, landing still finishes), Infinite fuel (on / off), Refuel |
| Run | Reset run (times and deaths) |
| Speed | x0.25 to x6 (Time.timeScale; the pause still stops the game) |
| Screen | Hide UI (HUD, fuel, time; the camera canvases too) |
| Go to scene | every scene of the build |

The two typed codes of v2.0 stay: **I D K F A** = next level (once per level), **I D D Q D** = No crash on / off (the same switch as the panel's). They do nothing while the panel is open.

`StrandedInTheDepthsSettings` (Tools > Stranded In The Depths Settings) got, all as enums with infotips: **Cheat panel** (On / Off), **Cheat Panel Key** (F2), **Typed Cheat Codes** (On / Off), **Osaka Studios Skip**. Its Inspector (`StrandedInTheDepthsSettingsEditor.cs`) has **QA cheats (Play only)** under the fields: the panel's buttons, the same code. "Restore Defaults" on top. The asset was not edited: the new options take their defaults.

If it fails: Settings > Cheat panel = Off removes the panel at once; Typed Cheat Codes = Off turns the two codes off.

## 4. Infotips (#STRANDED-TIPS1)

Every public field of the game's scripts has a `[Tooltip]` and every class a summary at the top: Movement, CollisionHandler, FuelSystem, Fuel, Timer, SceneMan, UIController, UIPause, MainMenu, ChangebtwScenes, DestroyPrefs, Music, Music05, QuitApp, Oscillator, the two cheat codes, OsakaStudios, the settings, the panel, StrandedScenes. The shared files already had theirs.

## 5. Shared tools (#STRANDED-TOOLS1)

Copied as they are in the other games (byte-identical, same GUIDs), all compile in Unity 2020.3:

- Editor: Animation Checker, Animation Event Checker, Missing Reference Checker, Missing Script Checker, Missing Scripts Cleaner, Scene / Prefab Defaults Checker, Scene Integrity Checker, Sprite Pivot Checker, Sprite Settings Checker, Play Mode Run Settings (Tools > Checkers), Asset Renamer, Create Animated Effect Object, Find Asset References, Sorting Layer Checker, Sprite Sheet Slicer, Trailer Tools (+ settings), Unused Asset Analyzer, Hierarchy Color (drawer, data, picker), Inspector Live Repaint, Settings Reset Defaults Header, Shared Tools Styles, Editor Destroyed Selection Guard, Game Diagnostics Menu.
- Runtime: Game Diagnostics (+ settings), Scene Defaults Checker Runtime, Defaults Checker Ignore Attribute, Hierarchy Color Marker / Style, Destroy This Game Object.
- `Tools/` (outside Unity): `audit_scene_data.py`, `audit_dead_guids.py`, `audit_animators.py`, `audit_anim_bindings.py`.
- What belongs to this game: `Assets/Scripts/Editor/SharedToolsProject.cs` (menu numbers, skip list: TextMesh Pro, BOXOPHOBIC, "(Not Used)", packages; trailer and Hierarchy Color paths) and `Assets/Scripts/SharedToolsProjectRuntime.cs`.

**Compared with the pillar projects** (Leo: the three pillar games are the reference; the small games are updated from them):

- **The pillar in the same Unity 2020.3:** the 36 shared files both have are byte-identical. Its files that this game lacks are its own (its opening builder, its settings, the DOTween menu): nothing to bring.
- **The Unity 6 pillar:** the shared files are the same (some only differ in line endings). What it has more is its own (controls / Rewired, cars, tracks, its audio, bitmap fonts) or not needed here (`BuildCompressionTools`: the Build already passes LZ4HC; the layer drawers need attributes this game does not use). `MenuSocialLink.cs` is the small games' version (the pillar keeps its own).
- **The adventure-game pillar:** its extra Editor files all build its scenes or handle its systems (rain, episodes, notebook): nothing that applies here.

**Fonts (#STRANDED-FONT1).** Compared with the other games: five "(Not Used)" fonts were different only here. Agency Bold, Agency Regular and Conthrax SB had their own GUIDs (now the shared ones, in the `.ttf.meta` and the text asset next to each); BradBunR and Chunkfive had " Font" in the name (now `BradBunR (Not Used).ttf`, `Chunkfive (Not Used).otf`, as everywhere else). Nothing in the game uses them. Now the 112 fonts are the same set as in the other games.

**Marketing.** The game's two logos moved to `Marketing/Logos` (outside Unity), as in the other small games. No video and no devlog of this game exist, so nothing for those.

## 6. Not Used and missing (#STRANDED-NOTUSED1)

Nothing deleted. What Unity says the build does not use (the dependencies of the 12 build scenes and `Resources`), only in the game's own folders (the bought packs, fonts and TextMesh Pro untouched):

- Top of `Assets`: renamed with " (Not Used)": `AVGN 01/02.png`, `Mountains 2.png`, `NML.psd`, `Obstacle 001.prefab` (the levels have their own obstacles), `Rocks Mountain 01/02.FBX`, `Sphere.prefab`, Osaka Studios logos 01 and 16.
- Into a `Not Used` folder next to where they were (same names): 174 materials of `Materials` (the Snowy Rock series, the old ground / rock / snow ones, `Bar.mat` and the two Stylize Snow with dead textures), 47 of `Textures` (old textures, skybox pictures, terrain layers no terrain uses), 8 of `Particle System` (the particle prefabs: the rocket carries its own copies), `UI/UI_Panel.png`.
- Scripts already moved earlier in this revision: `Cheats.cs`, `ScoreManager.cs`, `MusicControl.cs`, `CameraMovement.cs` to `Assets/Scripts/Not Used` (no scene or prefab uses them).
- Checked after the move: every file the build uses is still in place.

**Missing / broken, found by the shared audits and checkers:**

- Ours: the dead click entry in PreLoad (#STRANDED-ANYKEY1) and the rocket's dead Animator controller (#STRANDED-ROCKET-ANIM1), both fixed. 0 missing scripts in the build scenes.
- In the bought packs (not touched, not in the build): BOXOPHOBIC (one asset with a missing script, sky materials with dead sprite ids), `_LightBeams` (meshes missing on its demo prefabs, a demo controller). `audit_animators.py` stops with an error on that `_LightBeams` controller (the shared script, not edited). The game itself has no animations of its own (`audit_anim_bindings`: 0).

## 7. Checks

**Compile.** Unity 2020.3.49f1's own compiler (Roslyn, C# 8, the project's references and defines): runtime and Editor scripts, 0 errors, 0 warnings.

**Unity, a copy of the project** (`Assets`, `Packages`, `ProjectSettings`, `Library` copied apart, opened in batch mode; the repo was never opened):

| | Build scenes (12) |
|---|---|
| Scene Integrity Checker | 12 clean: no truncation, no duplicate ids, no dangling references |
| Missing Script Checker | 0 in every scene and prefab |
| Missing Reference Checker | only the rocket's controller (fixed) and the `_LightBeams` pack's demo prefabs |
| Scene / Prefab Defaults Checker | per-scene values only (section 1) |

**Play test** (Unity's Play Mode test runner on the copy; the test file stayed in the copy), 0 errors in the whole run:

- Intro → `01 - Main Menu` (the cheat panel exists from the intro on).
- Start: the run's keys deleted, Unity's full-screen key kept → `02 - PreLoad` → `Level 01`; HUD "Level 01", time "0:01.55", music and keeper alive.
- Crash in Level 01: deaths 1, the time goes on (4.14 s, was 1.56), the keeper survives, one music.
- Landing: `Level 02`, Level 01's time saved, HUD "Level 02".
- Cheats: No crash on; Infinite fuel keeps the tank; half a tank moves the icon to about half; Refuel; Hide UI hides the HUD canvas and brings it back; pause with speed x2 = timeScale 0, resume = 2; Finish level saves the time and goes to Level 03.
- Level 05: Music gone, Music05 playing; restart keeps one Music05; Pause > Main Menu with no error, music and keeper gone.
- Final Score: each level as the difference of the saved times, total and deaths right; times "1:05.23", "0:59.99", "0:03.50".

**Not checked:** the cheat panel with the eyes (IMGUI does not draw in batch mode), a build. Section 8.

## 8. To test (Leo)

- [ ] Open the project in Unity 2020.3.49f1: no red in the Console. (Unity re-imports the moved files the first time: wait for it.)
- [ ] Play from `00 - Osaka Studios`: the logo (sharper) fades in, waits, fades out, the menu. Play again and skip it: short fade to black, the "Yooo" fades with it.
- [ ] Start, PreLoad, Level 01: the HUD says "Level 01"; the time reads like "0:05.20".
- [ ] Crash in Level 01: deaths and time go on (before, they went back to 0).
- [ ] The fuel icon goes down while you burn fuel, up at the pad and with a fuel can.
- [ ] Pause > Restart and Pause > Main Menu from Level 01 after a crash, and from Level 05: no red.
- [ ] F2: the panel; try each button. IDKFA and IDDQD still work (with the panel closed).
- [ ] Finish the game: the Final Score table.
- [ ] Tools > Stranded In The Depths Settings in Play, in a level: move **Level Darkness** and watch the level; **Test the fade** plays the fade again. Leave the value you like (0 = no darkness).
- [ ] Tools > Stranded In The Depths Settings in Play: the QA cheats rows.
- [ ] Level 06 (F2 > scene list): land, then fly left past the landing pad and out of the screen: a crash, the level again. Level 07: fly up past the pad, out of the screen: the same. (#STRANDED-ESCAPE1)
- [ ] The Console shows `[Diag]` lines (start, scenes, levels, crashes, fuel, cheats) and a SUMMARY when Play stops.
- [ ] A Windows build: play a bit, close, open the Player.log (README): the same `[Diag]` lines.
