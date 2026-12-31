# Stranded In The Depths: documentation

**Spanish: the game has no Spanish text.** The Mac readme of the build is neutral (tú), and so is any Spanish added later. Confirmed by Leo, 2026-12-25 (#ES-REGISTER1). The itch.io pages and devlogs stay in Argentine Spanish.

Unity 2020.3.49f1. The project is at the root of the repo.

| Document | What it is |
|---|---|
| [Changelog-2026-12-16.md](Changelog-2026-12-16.md) | Project at the root, fonts, marketing, build tool; what to test and how to undo |
| [Changelog-2026-12-16b.md](Changelog-2026-12-16b.md) | Five more fonts, "(Not Used)" (#FONTS-SYNC3) |
| [Changelog-2026-12-16c.md](Changelog-2026-12-16c.md) | Unity 2020.3.27f1 > 2020.3.49f1, the security fix (#UNITY-2020-49) |
| [Changelog-2026-12-16d.md](Changelog-2026-12-16d.md) | Icons to Leo's pages; credits with Osaka Studios; identifier and names (#SOCIAL1, #CREDITS-LEO2, #APP-ID1) |
| [Changelog-2026-12-16e.md](Changelog-2026-12-16e.md) | Icons of the menu chosen in the settings, version 3.0 on the screen: which ones, their order and their links; live outside Play too (#SOCIAL-ROW1, #SOCIAL-LIVE1, #VERSION-LABEL1) |
| [Revision-Console-Cleanup-2026-12-16.md](Revision-Console-Cleanup-2026-12-16.md) | The console cleanup (#CONSOLE-CLEAN1), file by file |
| [Changelog-2026-12-17.md](Changelog-2026-12-17.md) | Revision: run no longer reset by a crash in Level 01, pause errors, fuel icon, diagnostics in the log, F2 cheat panel, settings, infotips, shared tools, intro, numbered scenes, Not Used (#STRANDED-*) |
| [Revision-Stranded-2026-12-17.md](Revision-Stranded-2026-12-17.md) | The revision in detail: every finding, what was done, how it was checked and what to do if it fails |
| [Changelog-2026-12-18.md](Changelog-2026-12-18.md) | Screen shape: the same 16:9 picture on every screen, black bars where it does not fit, canvases on Expand (#SCREEN-SHAPE1) |
| [Changelog-2026-12-18b.md](Changelog-2026-12-18b.md) | Review of the revision: rocket on its plane, music after cheat jumps, cheat jump from the pause, Final Score (#STRANDED-PLANE1, #STRANDED-MUSIC2, #STRANDED-CHEATS2, #STRANDED-SCORE1) |
| [Changelog-2026-12-18c.md](Changelog-2026-12-18c.md) | Second review, the whole game: a fuel can counts once, the launch pad keeps filling while the rocket rests on it, Frost log and material leak (#STRANDED-FUELCAN1, #STRANDED-PADFUEL1, #STRANDED-PERF1) |
| [Changelog-2026-12-18d.md](Changelog-2026-12-18d.md) | The Osaka logo keeps its shape, web size 960 x 540, application identifier; Leo's decisions (#STRANDED-LOGO1, #STRANDED-PROJECT1) |
| [Changelog-2026-12-18e.md](Changelog-2026-12-18e.md) | Missing references and animations checked: nothing broken in the build; Pixelnauts Font finds its .ttf; audit_animators fix (#STRANDED-FONTREF1, #TOOLS-ANIM1) |
| [Changelog-2026-12-18f.md](Changelog-2026-12-18f.md) | The checkers skip the light-beam pack's two broken demo prefabs (#STRANDED-LIGHTBEAMS-SKIP1) |
| [Changelog-2026-12-18g.md](Changelog-2026-12-18g.md) | A sound for the typed cheat codes IDKFA / IDDQD, chosen in Settings > Cheat Sound (#CHEAT-SFX1) |
| [Changelog-2026-12-18-Screenshots.md](Changelog-2026-12-18-Screenshots.md) | itch.io screenshots in 16:9, 1920 x 1080: menu and four levels; the old 16:10 two are "(Not Used)" (#STRANDED-SHOTS1) |
| [Changelog-2026-12-18-Parity.md](Changelog-2026-12-18-Parity.md) | Web Gzip + fallback and memory 32 like every game; README Marketing section (#WEB-GZIP1, #WEB-MEM1, #MARKETING-README1) |
| [Changelog-2026-12-18-User-Settings.md](Changelog-2026-12-18-User-Settings.md) | Unity's UserSettings folder (this computer's editor preferences) ignored by git, as in every other game (#GIT-USERSETTINGS1). |
| [Changelog-2026-12-18-Settings-Test-Buttons.md](Changelog-2026-12-18-Settings-Test-Buttons.md) | Each test button of the settings right under the field it tests (#SETTINGS-TEST-PLACE1) |
| [Changelog-2026-12-30.md](Changelog-2026-12-30.md) | The phone work read again, line by line: a browser that refuses the sound still loads the game, the list of fingers does not grow, the README up to date, and what is known and left (#REVIEW-PHONE1); afternoon: the touch stick no longer flips when another finger comes down (#STICK-JUMP1); the archive copies in Project Files & Misc named with version and date (#ARCHIVE-NAMES1); v3.01 on itch.io with the new logo, devlog 02 posted (#ITCH-UP-301); 2026-12-31: screenshots named `<Game> - Screenshot - NN` in every repository (#SHOT-NAMES1); the itch short description saved in `Itch Short Description.txt` (#PROFILE-ORDER1); the page text byte-for-byte the one on itch (#ITCH-EQUAL1); an extra trailer line taken out of every commit message, old and new commit numbers in `Commit-Hash-Map-2026-12-31.txt` (#HISTORY-CLEAN1); the GitHub About saved in `Marketing/GitHub About.txt` (#GITHUB-ABOUT1); notes reworded with no tool names (#NOTES-CLEAN1); the "(next build)" page text renamed to the live name and the older texts to Not Used; the itch.io page checked against the new builds (#ITCH-OLD-OUT1); the devlog links complete and the devlog notes up to date (#ITCH-FIX1); the archive copy outside the repo brought up to date (#ARCHIVE-UPDATE1) |
| [Changelog-2026-12-28.md](Changelog-2026-12-28.md) | A faster first Play after a change (#PLAY-FAST1); The phone upright, more speed, a loading bar that only goes forward, no hover sound with fingers, arrows or a stick, levels that fill the screen (#MENU-LOUD1, #TOUCH-SWAP1, #TOUCH-STICK1, #TOUCH-WIDE1, #TOUCH-UPRIGHT1, #HUD-RATE1, #WEB-BAR1, #WEB-BAR2, #WEB-FOR-PHONES1, #FINGER-HOVER1, #GUI-OPEN1); the F2 panel without capitals (#F2-CAPS1); a press that is seen, a blink while the sound of a button that changes the scene is heard (#MENU-PRESS1, #MENU-BLINK1), every button blinks (#MENU-BLINK2), and a sound when the pause opens and closes (#PAUSE-SOUND1); a big download is announced on phones (#WEB-HEAVY1); a tap made while loading does not skip the logo (#OSAKA-EARLYTAP1), the notes of the first screen of one size (#WEB-TEXTSIZE1); on a phone one tap skips the logo, from its first moment (#OSAKA-ONETAP1, #OSAKA-FINGER1); the short sounds are whole on an iPhone (#WEB-SHORTSFX1); an iPhone in silent mode no longer mutes the game (#WEB-RINGER1); on a phone the stick is the first choice (#TOUCH-STICK2); the public texts up to date (#DEVLOG-UPDATE1); the infotips up to date (#INFOTIPS2); everything looked at once more, phone fixes only on phones (#REVIEW-ALL1, #STUTTER-CAP2, #DUST-SORT2); only this game in its notes (#ONLY-THIS-GAME1) |
| [Rescaled-Assets-2026-12-26.md](Rescaled-Assets-2026-12-26.md) | Every picture drawn re-scaled (a scale that is not 1), one by one: its scale, its final PPU and where it is |
| [Transform-Scale-Audit-2026-12-18.md](Transform-Scale-Audit-2026-12-18.md) | Which objects have a scale that is not 1, and how to fix them |
| [Changelog-2026-12-18-Itch.md](Changelog-2026-12-18-Itch.md) | itch.io: v3.0 up (v2.0 hidden), frame 960 x 540, 16:9 screenshots, Last update December 18, devlog 01 (#ITCH-UP5) |
| [Changelog-2026-12-18-Itch-b.md](Changelog-2026-12-18-Itch-b.md) | Old v2.0 files deleted from itch, the two old screenshots deleted (#ITCH-UP6) |
| [Changelog-2026-12-18-Itch-c.md](Changelog-2026-12-18-Itch-c.md) | itch.io: 7 gameplay screenshots, no menu and no ending; files renumbered to the page order (#ITCH-SHOTS7) |
| [Changelog-2026-12-18-Arcade-Tall-Font.md](Changelog-2026-12-18-Arcade-Tall-Font.md) | Arcade Tall 6x11: an original tall, outlined arcade bitmap font (TextMeshPro) in the Fonts folder, plus its generator `Tools/arcade_tall_font.py`; nothing uses it yet; the Bitmap Colored shader it needs added (#ARCADE-TALL-FONT1) |
| [Changelog-2026-12-19-Itch.md](Changelog-2026-12-19-Itch.md) | itch.io: tonight's builds uploaded in place, no devlog (#ITCH-UP9) |
| [Changelog-2026-12-27-File-Names.md](Changelog-2026-12-27-File-Names.md) | One file, one name: the files renamed so that the same file is called the same everywhere (#ONE-NAME1) |
| [Changelog-2026-12-26.md](Changelog-2026-12-26.md) | The last full pass before the 3.01 builds: each song unpacked once in the browser, a sharp picture on phones, dead buttons out of the Final Score, the run time in the log, settings written; the game pauses by itself on a phone when its page is hidden (#FINAL-PASS1, #WEB-SONG1, #WEB-PHONE1, #AUTO-PAUSE1); the cheat panel closes with a click anywhere, and nothing held counts when it closes (#CHEAT-CLOSE3, #CHEAT-HELD1); silence while the web page is hidden (#WEB-SOUND3) |
| [Changelog-2026-12-27.md](Changelog-2026-12-27.md) | From the first try on a real iPhone: two fingers at once, bigger arrows, the buttons at the edge, speed on phones and the phone page in seven languages (#TOUCH-LIFT1, #TOUCH-BIG1, #TOUCH-EDGES1, #STATIC-WEB1, #SHADOW-WEB1, #DUST-SORT1, #DIAG-PHONE1, #STUTTER-CAP1, #WEB-LANG1) |
| [Changelog-2026-12-25.md](Changelog-2026-12-25.md) | The rocket with fingers on a phone, vibration of the gamepad and the phone, web page for phones; the white band of Level 07, the Final Score columns, the font of the title, the new logo, cover and page art, the pause buttons (#LEVEL07-BAND1, #SCORE-ALIGN1, #TITLE-FONT1, #TITLE-ART1, #PAUSE-LOOK1) |
| [Changelog-2026-12-24.md](Changelog-2026-12-24.md) | Smooth rocket, arrows and gamepad to fly, countdown after the pause, menus with keys and sounds, pause and Final Score fixed, F2 panel, music in memory, tools, fonts, packages, names |
| [Curation-2026-12-24.md](Curation-2026-12-24.md) | Everything done in 2026, checked one by one; what was added, what does not apply |
| [Revision-Screen-Shape-2026-12-18.md](Revision-Screen-Shape-2026-12-18.md) | The screen shape in detail, with before/after screenshots (`Screenshots/Screen-Shape-2026-12-18`) |

## Scenes

Numbered as in the other games: `00 - Osaka Studios`, `01 - Main Menu`, `02 - PreLoad`, `03 - Level 01` to `09 - Level 07`, `10 - Credits`, `11 - Final Score`. The names typed in scenes and prefabs (Next Scene, Start Scene, Main Menu, Scene Name) and the saved level times use the name WITHOUT the number ("Level 01"): `StrandedScenes` finds the scene either way.

## Controls

| | Keyboard | Gamepad | Fingers (phone, tablet) |
|---|---|---|---|
| Turn | A / D, left / right arrows | Left stick | The stick at the left (or two arrows: pause > Move) |
| Engine | Space, up arrow | First button (A) | The rocket at the right, held |
| Pause | Esc | Start | The button at the top left |
| Menus | W / S, arrows; Enter or Space | Left stick; first button | A tap |

## Settings

**Tools > Stranded In The Depths Settings** (`Assets/Resources/StrandedInTheDepthsSettings.asset`). Every option has an infotip: rest the mouse on its name. "Restore Defaults" at the top puts the values of the code back.

- **Levels > Out Of Level / Out Of Level Margin:** flying out of the level is a crash (default) or nothing (as v2.0); how far out of sight it counts (2 = the whole rocket). Levels 06 and 07 have openings near the landing pad (#STRANDED-ESCAPE1).
- **Levels > Rocket Depth:** Locked (default) = the rocket keeps its starting depth, a hit never pushes it behind the cave walls; Free = as v2.0 (#STRANDED-PLANE1).
- **Levels > Launch Pad Refuel:** While Touching (default) = the launch pad keeps filling the tank while the rocket rests on it; On Touch Only = as v2.0, only when the touch begins (#STRANDED-PADFUEL1).
- **Levels > Smooth Motion:** On (default) = the rocket and the camera are drawn in between the physics steps, so they move in every frame; Off = as before (#STRANDED-SMOOTH1).
- **Levels > Resume Countdown:** seconds counted down after the pause (1 = default; 0 = at once) (#RESUME-CD1).
- **Menus > Menu Volume:** how loud the hover and click sounds are (1; 0 = silent) (#STRANDED-MENUKEYS1).
- **Mouse > Mouse Pointer:** Hidden In Builds Only (default) = in a build it hides while the keys are used; Hidden With Keys = in the editor too; Always Visible (#CURSOR-HIDE1).
- **Touch > Touch Controls:** On (default) = a phone or tablet shows buttons for the thumbs in the levels; Off = none (#TOUCH1).
- **Touch > Pause When Hidden:** On (default) = in the browser of a phone or tablet the pause is open after a call, another app or tab, or a locked screen; Off = the game goes on. Computers do not use it (#AUTO-PAUSE1).
- **Vibration > Vibration, Vibration Strength, Engine Vibration:** what vibrates (Gamepad And Phone by default), how strong everything is (1), and the hum of the gamepad while the engine fires (0.15; 0 = none) (#VIBRATE1).
- **Editor > Edit Mode Black Screens:** Hidden (default) = the black fade pictures are not drawn while you edit; Shown (#EDIT-BLACK1).
- **Screen > Screen Shape:** how the picture fits a screen that is not 16:9: Exact 16x9 (default: the 16:9 picture, black bars where it does not fit), Keep 16x9 Picture (bars only on narrower screens), Fill Screen (no bars, the sides are cut). Live in Play.
- **Cheat panel:** On / Off and its key (F2). On in every build, release too; Off for a build without cheats.
- **Typed Cheat Codes:** IDKFA (next level) and IDDQD (no crash), as in v2.0. On / Off. **Cheat Sound**, its volume and its files: what is heard when a code is typed (#CHEAT-SFX1).
- **Osaka Studios logo:** how it can be skipped (key, button or click / key or button only / no skip).
- **Levels > Level Darkness:** how dark the level stays after its fade from black (0 = none, default; 0.1 = as in v2.0). Live in Play; **Test the fade** under the settings plays the fade again.
- **Social icons:** Shown or Hidden; which ones, their order and links.
- Under the settings, **QA cheats (Play only)**: the same buttons as the F2 panel.

## Cheat panel (F2)

F2 in Play (Editor or any build) opens it; F2, Esc or a click outside closes it. Level (next, restart, finish), Rocket (no crash, infinite fuel, refuel), Run (reset times and deaths), game speed x0.25 to x6, hide UI, go to scene. Rest the mouse on a button to see what it does. While it is open the game goes on but gets no mouse or keys: the rocket falls if it was in the air.

## Diagnostics (the log)

Everything that helps to find a bug is written as `[Diag]` lines: start (version, platform, screen), scenes, level start, every crash (what was hit, deaths, run time), landing, out of fuel, refills, run reset, Final Score, pause, every cheat, focus lost / back, timeScale changes, slow frames, every error with its context and, when Play stops or the game closes, a summary.

- **Tools > Diagnostics** turns it on / off (on by default); **Tools > Diagnostics Settings** chooses what is written.
- In the Editor: the Console and `%LOCALAPPDATA%\Unity\Editor\Editor.log`.
- In a build, the Player.log: Windows `%USERPROFILE%\AppData\LocalLow\Osaka Studios\Stranded In The Depths\Player.log`, Mac `~/Library/Logs/Osaka Studios/Stranded In The Depths/Player.log`, Linux `~/.config/unity3d/Osaka Studios/Stranded In The Depths/Player.log`. The web build writes to the browser's console (F12).

## Tools

The shared tools, the same files as in the other games (the pillar games are the reference; never edit them here: what belongs to this game is in `SharedToolsProject.cs` and `SharedToolsProjectRuntime.cs`):

- **Tools > Checkers:** Animation, Animation Event, Missing Reference, Missing Script, Prefab / Scene Defaults, Scene Integrity, Sprite Pivot, Sprite Settings. Each one can run by itself when Play starts (the check mark) or now ("Run ... Now").
- **Tools > Asset Renamer, Create Animated Effect Object, Find Asset References, Missing Scripts Cleaner, Sorting Layer Checker, Sprite Sheet Slicer, Trailer Tools, Unused Asset Analyzer.**
- **GameObject > Hierarchy Color:** colours for the Hierarchy.
- **`Tools/` (outside Unity, read-only checks):** `python -I Tools/audit_scene_data.py .` (missing assets, scripts, sprites, layers), `audit_dead_guids.py` (references to files that do not exist), `audit_animators.py` and `audit_anim_bindings.py` (animations). Their findings in the bought packs (BOXOPHOBIC, `_LightBeams`) are not ours.

## Make a build

**Tools > Build: All Platforms**, or one platform at a time. Check name and version in the window, then Build. The folders and the zips for itch.io come out in `Builds/` (git ignores it).

- The Mac build carries "Mac Users - How To Solve Unity Export Errors (Grant Permissions).txt" next to the .app and in the zip. Nothing to copy by hand.
- `Assets/Scripts/Editor/BuildAllPlatformsTools.cs` is the same file in every project. A change to it goes to all of them. What belongs to this game (default name, output folder, scenes) is in `SharedToolsProject.cs`, next to it.

## Marketing

The itch.io page: https://osakastudios.itch.io/stranded-in-the-depths. `Marketing/` holds this game's material and is the source of truth (a backup of every page lives in the studio's marketing backup):

- `Itch.io Covers`: the 630 x 500 cover itch.io shows, its 1260 x 1000 master and the original art
- `Itch.io Page`: the page texts (`Description (itch).html` = what is live since the new builds; the texts before it are in `Not Used`, #ITCH-OLD-OUT1), header, background, theme and section headers
- `Itch.io Screenshots`: the nine on the page since the 3.01 builds (2026-12-31), 01 to 09, 16:9 (#SHOTS-NEW1); the ones of before are in `Not Used`
- `Itch.io Devlogs`: 01 and 02 posted (02 with the 3.01 builds, 2026-12-31)
- `Logos`: the game's logos. In use: 03 (the title screen) and 04 (the same with black bars: the cover and the game's icon)
- `Mac Fix (Unsigned Apps).txt`: what to answer a player whose Mac says the app is damaged

When the page changes on itch.io, change it here too (and the backup).

## Fonts

- 116 fonts, the same files in every project. This game uses Astron Boy, Astron Boy Video and Pixelnauts, in `Assets/Fonts`. The rest are in `Assets/Fonts/Not Used`.
- A font or text atlas nothing uses ends in "(Not Used)". When the game starts to use one, take the suffix off and move it, always with its `.meta`.
- Astron Boy Italic and Wonder are "(Not Used)" but still go in the build: they are the reserve of two fonts in use. Do not delete them.
- A new font goes to every project, as "(Not Used)" where it is not used.
- Licences: `Assets/Fonts/Licenses`. Not every font has one: check before using a new one in a build.

## Assets nothing uses

They are never deleted: they go to a `Not Used` folder next to where they were, with "(Not Used)" in the name and their `.meta`.
