# Stranded In The Depths: changelog 2026-12-24, smooth rocket, arrows and gamepad, menus with keys and sounds, Final Score, shared tools, fonts, packages, names

### Summary
```
The rocket and the camera move smoothly at any frame rate, it also flies with the arrows and a gamepad, a 1-second countdown after the pause, menus with keys, gamepad and sounds, the pause is no longer dark in the fade, the Final Score fits the screen, the F2 panel keeps its clicks and keys, music streams, Quit on the web goes back to the logo, shared tools fixed, four new fonts, packages, names in order (#STRANDED-SMOOTH1 #STRANDED-FLYKEYS1 #RESUME-CD1 #STRANDED-MENUKEYS1 #MENU-KEYHELD1 #SFX-RELEASE1 #STRANDED-PAUSEDARK1 #STRANDED-SCORE2 #CHEAT-CLICK1 #CHEAT-INPUT1 #CHEAT-CLOSE2 #AUDIO-LOAD1 #WEB-EXIT1 #CURSOR-HIDE1 #EDIT-BLACK1 #SETTINGS-HIDE1 #TOOLS-FIX24 #BUILD-ALL12 #FONTS-EVEN1 #FONT-WARN1 #EDITOR-PACKAGES1 #STRANDED-NAMES1 #ES-NEUTRAL1 #GIT-EOL1)
```

### Description

Everything done in this game in 2026, checked again, and what applies or not: [Curation-2026-12-24.md](Curation-2026-12-24.md).

**Smooth motion (#STRANDED-SMOOTH1).** The physics moves the rocket 50 times a second. Measured in Level 01, the rocket stood still in 17% of the frames at 60 Hz and in 65% at 144 Hz, and the camera with it. Now both move in every frame.

- The rocket uses Unity's Interpolate. For that the turn goes through the physics: writing the Transform every frame cancels it.
- The flight is the same: thrust, turn, fuel and crashes. What is seen comes up to 0.02 s later.
- Settings > Levels > Smooth Motion: On (default) / Off, live in Play. (`Movement.cs`)

**Arrows and gamepad to fly (#STRANDED-FLYKEYS1).** Leo: yes. A, D and Space work as before.

- Turn: left and right arrows, or the gamepad's left stick. Half pushed, the stick turns slower; never faster than a key.
- Engine: the up arrow, or the gamepad's first button (A on an Xbox one).
- Pause: Start on the gamepad, besides Esc. In a browser and on a Mac that button has another number, already set apart.
- The controls line before Level 01 now says "CONTROLS? A, D, SPACE, ARROWS, GAMEPAD." It has to stay about that long: the story goes on in the same line.
- On a Mac the numbers of the first button and Start depend on the gamepad and its driver. The D-pad does nothing.
- Files: `Movement.cs`, `UIPause.cs`, `02 - PreLoad`.

**Countdown after the pause (#RESUME-CD1).** Leo: "ACA SI". Resume, Esc or Start first count down 1 second ("Resuming 1.000" to 0.000) with the level, its clock and its music still stopped, so the hands get back to the keys.

- Esc or Start during the count opens the menu again. F2, while open, holds the count. Restart Level and Main Menu do not count.
- Settings > Levels > Resume Countdown: 0 to 5 seconds, 0 = at once. The text is `Resume Countdown`, inside `Pause Menu`, in `Canvas.prefab`. (`UIPause.cs`)

**Menus with keys, gamepad and sounds (#STRANDED-MENUKEYS1, #SFX-RELEASE1).** The main menu and the pause.

- One button is always lit: the one under the mouse or the one picked with W / S, the arrows or a gamepad. Enter, Space or the gamepad's first button presses it.
- Main menu: the lit text is white. Before, nothing changed under the mouse. The pause lights in green, with its own picture, as before.
- Hover and click sounds: `UI Hover (On Hover 01) - 01.mp3` and `UI Confirm (Confirm 09) - 01.mp3`, in `Assets/SFX & Music`. With the mouse the click is heard on release, together with the action. It is heard to its end when the scene changes, and Quit waits 0.4 seconds for it.
- Resume with Space does not fire the engine until Space is let go.
- **A serious bug of the first version of these menus, fixed the same day, never in a build of the page (#MENU-KEYHELD1):** after New Game, Resume or Restart with Enter or Space, Space no longer fired the engine. The key that pressed the button was never forgotten. Now it is watched every frame.
- The title also starts the game when clicked, as always; it is never lit by the keys.
- To change it: the `Menu Buttons` component (`Canvas` in `01 - Main Menu`; `Pause Menu` in `Canvas.prefab`). The colours are on each Button. The volume is in Settings > Menus > Menu Volume (0.7; 0 = silent). (`MenuButtons.cs`, new; `MainMenu.cs`)

**Dark pause (#STRANDED-PAUSEDARK1).** Esc in the first moments of a level stopped the fade from black half way, over the menu: it was dark or not seen. The menu is now drawn over the fade. (`UIPause.cs`)

**Final Score (#STRANDED-SCORE2).** The left edge of the screen cut the L of Level 01 to 04, and a level time of 100 seconds or more ran over the other column or out of the screen. The table is smaller (Scale 0.8, was 1.09), in even rows and columns, and 1234.56 fits. (`11 - Final Score`)

**F2 panel.** While it is open the level goes on, but the game gets no mouse or keys.

- A click on the panel no longer reaches the menu behind it. Switching the input module off was not enough. (#CHEAT-CLICK1)
- The keys and the gamepad do not fly the rocket: it falls if it was in the air. The pause, the logo, the typed codes and the "press any key" screens wait too. (#CHEAT-INPUT1)
- The click or key that closes the panel does nothing in the game. (#CHEAT-CLOSE2)

**Music (#AUDIO-LOAD1).** The three songs (7.5, 9.7 and 1.2 MB) were unpacked whole in memory when their scene opened. They now stream from the disk (Load Type). They sound the same.

**Quit on the web (#WEB-EXIT1).** A page cannot close itself, and Quit could leave it dead. It now goes back to the logo. On a computer it closes the game, as always. (`MainMenu.cs`)

**Mouse pointer (#CURSOR-HIDE1).** In a build it hides when a key is used and comes back when the mouse moves or clicks. The pause and F2 always show it. In the editor it always shows. Settings > Mouse > Mouse Pointer: Always Visible / Hidden With Keys / Hidden In Builds Only (default). (`MousePointer.cs`, new)

**Black screens while you edit (#EDIT-BLACK1).** The logo scene, the seven levels and `Canvas.prefab` were black in the Game view because of their fade picture. It is not drawn while you edit, and a click goes through it. In Play and in builds it is there as always; the scenes did not change. Settings > Editor > Edit Mode Black Screens = Shown draws it again. (`Editor/EditModeBlackScreens.cs`, new)

**Settings hides what does nothing (#SETTINGS-HIDE1).** Cheat Panel Key while the panel is off, the cheat sound while the typed codes are off, its volume and files while the sound is Off, Out Of Level Margin while leaving does nothing, the row of icons while the icons are hidden. The values stay. (`StrandedInTheDepthsSettingsEditor.cs`)

**Names (#STRANDED-NAMES1).** The GUIDs are the same, so nothing loses its link.

- Files: `Night Mointains Lake` > `Night Mountains Lake`; inside it `BackMountans` > `Back Mountains`, `Background .png` > `Background.png`, `LAke` > `Moon Lake` (picture and material).
- Objects: the menu, pause and score texts called "Text" or "Text (1)" have the name of their button (`Resume Text`, `New Game Text`, `Level 01 Text`...); the menu's `Image` > `Background`; the controls screen's texts > `Story Text`, `Controls Text`; `Rock 39)` > `Rock 39` and `Music05` > `Music 05` in Level 05; the 22 copies "Rock 73 (1)"... in Level 07 > `Rock 99` to `Rock 120`; `Bulb1` and `Spotlight1` in the rocket > `Bulb`, `Spotlight`.

**Tools (#TOOLS-FIX24, #BUILD-ALL12).** Nine shared files brought up to date, the same as in every project. This game's copies had nothing of their own.

- **Build:** Cancel stops the whole run. A zip that could not be finished is deleted. If the preparation step fails half way, the project is put back. When it ends, Unity goes to Windows.
- **Missing Reference checker:** says how many prefabs it could not open, and is green only when there were none.
- **Prefab Defaults checker:** a cancelled run no longer ends in the green "All match".
- **Find Asset References:** a cancelled search says so; Project Settings files are searched too.
- **Unused Asset Analyzer:** "safe to delete" is now "check before deleting"; it counts more places where an asset can be used.
- **Asset Renamer:** a clip dropped alone is renamed. It does not run in Play.
- **Sprite Settings checker:** pictures marked Not Used are listed.
- **Hierarchy colours:** a project without `Assets/Scenes` is searched in all of Assets.

**Spanish of the Mac readme (#ES-NEUTRAL1).** Neutral (tú); it was Argentine. The game itself has no Spanish text.

**Fonts (#FONTS-EVEN1).** Four new ones in `Assets/Fonts/Not Used`, with their shared GUIDs: Nintendo NES Font v2, display font Arcade, display font Big v2, display font Upright. The other 112 were already the same files.

**Kanit fonts (#FONT-WARN1).** The 18 Kanit files, none of them used, go from Character "Dynamic" to "ASCII default set": fewer yellow "scheduled for reimport" warnings when Unity switches to Web and back.

**Unity packages (#EDITOR-PACKAGES1).** Version Control 2.0.4 > 2.0.7 and JetBrains Rider 3.0.21 > 3.0.36, both only for the editor. TextMeshPro stays at 3.0.6 and keeps its arrow in the Package Manager. To undo: put back the two files of `Packages`.

**Git (#GIT-EOL1).** `.gitattributes`: git keeps the line endings of text files even.

### Checked

In separate copies, Unity 2020.3.49f1. The project was then compared with them: the same files.

- It compiles with no errors, as for a Windows and a Web build.
- **Motion** at 30, 60 and 144 frames a second, Smooth Motion Off and On: no frame without movement with On, the same path (up to 0.04 units apart) and the same angle; a turn stops a spin the same way; the rocket rests on the launch pad.
- **Turning:** a key and a full stick turn at the same speed as before, half a stick at half, with Smooth Motion On and Off. The controls line does not touch the story, at 16:9 and 4:3.
- **Menus, with simulated keys and mouse:** what is lit, up and down, the sounds, the click on release and across the scene change, the title, a double press, Resume, Main Menu, the pause in the middle of the fade, F2 over the menu.
- **The whole way with simulated keys:** Enter on New Game, any key, Space, up arrow and gamepad button fire the engine; the same after Resume and Restart. Before the fix Space failed there.
- **Countdown:** 1 second, everything stopped, Esc back to the menu, F2 holds it, x2 speed after it, 0 = at once. Seen at 16:9 and 4:3.
- **All the scenes** open with 0 errors, each level with its music, and the rocket does not crash by itself.
- **The run:** crash and level again (one death, the time goes on), out of fuel over the launch pad, landing and next level, Restart, F2 speeds with the pause, out of the level in Level 06, Level 07 to the credits, the Final Score with long times.
- **While editing:** the black pictures are not drawn in the logo, Level 01 and Level 07, and the scenes stay unchanged. No missing scripts there.
- Pictures of the menu, the pause and the Final Score at 16:9, and of the menu and the pause at 4:3.

**Not checked:** a real mouse, keyboard or gamepad (Resume with Space, the arrows, the stick and Start need real ones), how the motion feels in the hand, and a build (Quit on the web, the pointer).

### If something fails

- The rocket feels odd: Settings > Smooth Motion = Off. That is the motion of before.
- Music that cuts or starts late: the song's Load Type back to Decompress On Load.
- Pointer: Settings > Mouse Pointer = Always Visible.
- A font asks to be reimported, or an asset lost its link: Assets > Refresh, then send the Console.

### Last review, the same night (#LAST-REVIEW1)

The whole change and all the game's scripts read again. No bug found in the flight, the menus or the F2 panel. Only texts were wrong:

- **Infotips of the rocket (`Movement`):** they still named only Space, A and D. Now also the arrows and the gamepad. (`Movement.cs`)
- **A comment of the Settings inspector** still said that every field is drawn: the ones that do nothing are hidden since today. (`StrandedInTheDepthsSettingsEditor.cs`)
- **Docs/README.md:** two documents of 2026-12-18 were not in the list.

**Checked** in a copy, Unity 2020.3.49f1: 0 errors on compiling; Play from the logo through the menu and the controls screen to Level 01 with simulated keys, 0 errors. Space, the up arrow and the gamepad's first button fire the engine after New Game, and Space also after Resume and Restart.

**To test (Leo)**

1. Click `Player Rocket` and rest the mouse on Main Thrust and Rotation Thrust: the infotips name the arrows and the gamepad.
