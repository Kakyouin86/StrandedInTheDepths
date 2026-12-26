# Changelog 2026-12-25: the rocket with fingers, and vibration (#TOUCH1, #VIBRATE1)

Leo: "segui con Stranded. Tambien Rumble para el joystick, y mandale a la version mobile". For the web build opened on a phone from itch.io. Nothing was published.

## Before

On a phone the menus answered to a finger, but the rocket could not be flown: there were no keys. The web page said "WebGL builds are not supported on mobile devices". Nothing vibrated.

## Now

**Flying (#TOUCH1).** Buttons for the two thumbs, only when the game is played with fingers:

| Where | Button | What it does |
|---|---|---|
| Left | Two arrows | Turn the rocket. The thumb slides from one to the other without lifting |
| Right, big | A rocket | The engine, while it is held |
| Top left | Pause | Pauses |

- On a phone, wider than the game's 16:9 picture, they use the black bars at the sides.
- They show from the start on a phone or tablet, and with the first finger on anything else. They go away with the pause, after a crash or a landing, and when a gamepad is used. With a mouse and keys nothing changes.
- They are the prefab `Assets/Resources/Touch Controls.prefab`: places, sizes and colours are changed there. Pictures: `Assets/UI/Touch`. (`TouchRocket.cs`, new; `Movement.cs` and `UIPause.cs` ask it next to the keys)
- The story screen says "CONTROLS? THE BUTTONS ON THE SCREEN." with fingers; with keys the text is the same as before. (`TouchText.cs`, new, on `Controls Text` in `02 - PreLoad`)

**Vibration (#VIBRATE1).** On what is being played with: the gamepad, or the phone when fingers fly. With the keyboard nothing. (`StrandedVibration.cs`, new)

| Moment | Strength, seconds |
|---|---|
| Crash | 1, 0.5 |
| The tank runs out | 0.6, 0.25 |
| Landing | 0.5, 0.3 |
| Fuel can | 0.35, 0.1 |
| While the engine fires (gamepad only) | 0.15 |

Gamepads: Xbox and compatible on Windows, and any the browser can vibrate (Chrome, Edge). An iPhone does not let any web page vibrate it: only Android phones do.

**Stranded In The Depths Settings.** Touch Controls (On, Off), Vibration (Off, Gamepad Only, Phone Only, Gamepad And Phone), Vibration Strength and Engine Vibration. What does nothing with the chosen value hides.

**The game's menus: nothing was added.** The game has no options menu, so the switches are in Settings only.

**Web page (`Itch Embed`).** The notice about phones is gone. On a phone: TAP TO PLAY (TOCA PARA JUGAR) first, because an iPhone lets a page sound only after a tap; no zoom and no selecting with a long press; a full screen button where the phone allows it (Android, iPad; an iPhone does not). The icon of the page is the game's rocket instead of Unity's; the old one is `Assets/Not Used/Web Page Icon Of Unity (Not Used) - 01.ico`. Inside itch.io the tab shows itch.io's icon.

**Start of the gamepad in the browser (#WEB-START2).** It did not pause: in a browser Unity gives Start another number than the one written on 2026-12-24 (#STRANDED-FLYKEYS1). Now the page is asked. (`UIPause.cs`, `Plugins/WebGL/GameGamepads.jslib`, new)

## Checked

In a separate copy, Unity 2020.3.49f1, a web build in Chrome made to act as a phone (812 x 375, real touch events), with a pretend gamepad:

- No errors on compiling. TAP TO PLAY, the logo, the menu, the story and Level 01 with fingers only.
- Engine and an arrow at the same time, with two fingers. The pause button, Restart Level, and the buttons back after it.
- A crash: the phone is asked to vibrate 0.5 s. With the gamepad: the hum while the engine fires, and the crash; the finger buttons hide, and come back with the next finger.
- As on a PC (960 x 540, keys): no buttons, the same text as before, no vibration.
- Second build: Start of the pretend gamepad pauses and resumes; the story text fits its line; the landing (with the cheat Finish level) asks the phone for 0.15 s; at 667 x 375 the buttons cover neither the fuel nor the time.

## Not checked

Nobody felt the vibration on a real gamepad or phone. The fuel can and the empty tank were not reached. Nothing was seen on a real phone.

## To test (Leo)

1. On the phone, held sideways: fly Level 01 to the green platform with the two arrows and the engine.
2. Pause at the top left; Resume, Restart Level, Main Menu.
3. The story screen: the yellow line says "CONTROLS? THE BUTTONS ON THE SCREEN."
4. With the gamepad on the PC: a soft hum while the engine fires, a strong one on a crash, short ones on the landing, a fuel can and the empty tank. Start pauses, also in the browser.
5. With the keys: no buttons on the screen, no vibration.

## To undo

- **The buttons are in the way:** Settings > Touch Controls = Off.
- **The vibration annoys:** Settings > Vibration = Off, or lower the strength. Only the hum of the engine: Engine Vibration = 0.
- **Everything:** restore the files from git and delete `TouchRocket.cs`, `StrandedVibration.cs`, `TouchText.cs`, `Assets/Plugins`, `Assets/UI/Touch`, `Assets/Resources/Touch Controls.prefab` and `Assets/Not Used`, with their `.meta`.

## Version

**Version (#VERSION-01).** 3.0 is **3.01** now, in Project Settings > Player > Version and in the text of the main menu. Leo: "A TODOS los juegos les ponemos xx.01 en su version. Project settings y main menu. Porque todos salen con novedades." The builds on itch.io still say 3.0 until the next upload.

## Three things of the picture (#LEVEL07-BAND1, #SCORE-ALIGN1, #TITLE-FONT1)

Leo: "Stranded todo si".

- **Level 07, the white band at the start (#LEVEL07-BAND1).** It was not the floor: the picture `Moon.png` has the moon at the top and a white glare at the bottom, and in the level it is so big that the glare fell over the rocket. `Moon - 02.png` is the same picture cut around the moon, pixel by pixel, and the scene uses it with the moon in the same place and size. The whole picture stays as `Moon - 01 (Not Used).png`.
- **Final Score (#SCORE-ALIGN1).** The names of the levels start at the same place and the times end at the same place. They were centred, so each row moved with its own width. Only the scene `11 - Final Score`. Then the whole table was centred: the title on the middle of the screen, both halves with the same margin, `deaths` and `total time` over their half. The two placeholder texts in the Editor now read like the game (Play writes the real ones).
- **The title of the main menu (#TITLE-FONT1).** It was in Unity's default font. Now it is in Astron Boy Video, as NEW GAME and QUIT. Same size box, colour and shadow.
- **Checked:** in Play, in a copy, a photo before and after of each one, and of Level 07 at the start and at three heights of the climb: the moon, the texts and the cans are in the same place. Times of 9.78 to 1201.55 fit.

**To test (Leo):** 1. Main menu: the title has the lettering of NEW GAME. 2. F2 > Level 07: no white band; the rocket and its base show. Climb: the moon is at the top left. 3. Finish the game (or F2 > Final Score): names in line on the left, times in line on the right.

**To undo:** the band: in `09 - Level 07`, put `Moon - 01 (Not Used)` back in `Moon`, position 6.7, 38.2, -1.5. The table and the title: the two scenes from git.

## Mobile friendly on itch.io (#MOBILE-FRIENDLY1)

Leo, 2026-12-25: "ahora ya es todo Mobile friendly para todos esos juegos". Tick "Mobile friendly" on the page when the new builds go up, and take out the line of the description that says it does not run on phones. Until then the page has the old build, without finger controls.

The page text for that day is ready, Spanish and English: `Marketing/Itch.io Page/Description (next build).html` (the phone line, the finger controls, the iPhone sound line). **Not on the page yet.** The "last update" date in it is changed on the day of the upload.

## The pause menu: new buttons and a new accept sound (#PAUSE-LOOK1)

Leo: "Esa pausa es horrible. Cambia por favor los botones del fondo. Y cambia el ACEPTAR SFX por algun otro."

- **Buttons:** dark slanted plates, with the slant and the stripes of the game's lettering. The chosen one has the yellow of the fuel and the time; it turns orange while it is pressed. White letters (they were grey). `Assets/UI/Pause Button - 01 (Normal)`, `02 (Selected)`, `03 (Pressed)`.
- **Size and place:** 673 x 150 (they were 205 high), the three at the same distance. Main Menu covered part of "Fuel left".
- **Accept sound:** `UI Confirm (Arcade Pulse) - 02.wav`, short, made by the studio. In the pause and in the main menu, so both sound the same. The hover sound is the same as before.
- **Kept, not used:** the three old buttons in `Assets/UI/Not Used`, and `UI Confirm (Confirm 09) - 01 (Not Used).mp3`.
- **Checked:** in Play, in a copy, with simulated keys: logo, main menu, Level 01, pause, Resume with its count, Restart Level, Main Menu, no errors. Photos of the three states, in Level 01 and Level 05. Not heard by anyone, and not seen on a phone.

**To test (Leo):** if Unity asks about the scene, **Reload**. 1. Main menu: NEW GAME has the new accept sound. 2. Esc in a level: move with keys, mouse and gamepad. The chosen button is yellow. 3. Press each one.

**To undo:** `Canvas.prefab` and the main menu scene from git, and take "(Not Used)" out of the old files.

## The logo and the itch.io pictures, with the new title (#TITLE-ART1, 2026-12-26)

Leo: "Stranded no cambio ahora el logo? Bueno, asi." The title changed its lettering (#TITLE-FONT1) and these still had the old one.

- **Logo:** `Marketing/Logos/Stranded In The Depths - Logo 03.png` (the main menu without its buttons) and `Logo 04.png` (the same with black bars, for the cover and the icon).
- **Icon of the game** (Project Settings > Player > Default Icon): `Assets/Stranded In The Depths - Logo 04.png`.
- **itch.io:** cover 630 x 500 and 1260 x 1000, banner, page background and the six section headers. The headers use Astron Boy Video too.
- **Screenshots 01 to 09 (#SHOTS-NEW1, 2026-12-26):** nine, of Levels 02 to 07, all in play; Level 07 without the white band (#LEVEL07-BAND1). The old ones are in `Not Used`, numbered 01, 02, 03... with no gaps (never "08 - 02"), here and in the all-games backup.
- **How:** a small Windows build of a copy, only for the photos, so the light is the light of a build.
- **The old ones** are in the `Not Used` folder next to each new one; the old icon in `Assets/Not Used`.
- **Not done:** nothing went up to itch.io. It goes up with the 3.01 builds. The page keeps the old pictures until then.

**Checked:** a Windows test build of a copy: no errors, and the .exe carries the new icon.

**To test (Leo):** 1. Project Settings > Player: the icon has the new lettering. 2. Look at the cover, the banner and the nine screenshots.

**To undo:** put the files of `Not Used` back with their names, and `Logo 02` as the Default Icon.

## The page text and the devlog for the next build (#ITCH-NEXT1, 2026-12-26)

- The text was ready: `Marketing/Itch.io Page/Description (next build).html`.
- Devlog: `Marketing/Itch.io Devlogs/Stranded In The Depths - Devlog 02 (2026-12-25, ES-EN).md`, up to date with everything of these days. **NOT POSTED.**
- `Description (itch).html` was compared word by word with the live page: the same.
- Nothing went up to itch.io. The day of the build: that text, the "Last update" date in both languages, the nine screenshots and the devlog.
