# Changelog 2026-12-26: the last full pass before the 3.01 builds, the pause by itself on phones, and the cheat panel tried again (#FINAL-PASS1, #AUTO-PAUSE1, #CHEAT-CLOSE3)

Every script of the game read again, every scene, texture, sound, setting, page text and picture checked. The version stays 3.01. Nothing was published.

## 1. The songs in the browser (#WEB-SONG1)

- **What:** in the browser, every crash unpacked the whole song again (Hiroshima: about 67 MB; Be Alone: about 87 MB), for a copy of the music that is thrown away at once. Now each song is unpacked once and plays on through the crashes.
- **Why:** since 2026-12-24 the songs were "Streaming" everywhere (#AUDIO-LOAD1). A browser cannot stream them: it unpacks the song again for every copy. On a phone that is memory and a stop after each crash.
- **How:** Load Type is Decompress On Load, with a PC, Mac & Linux override = Streaming. On a computer nothing changes. (the `.meta` of the three songs in `Assets/SFX & Music`)
- **Checked:** web test builds, two crashes in Level 05. Before: the song unpacked three times. After: once. It starts with the level, stops in the pause, goes on after it, and survives the crash.

## 2. A sharp picture on phones (#WEB-PHONE1)

- **What:** the page drew the game at half the dots of a phone and stretched it: blurry texts and icons. Now it draws 2 dots per point. (`Assets/WebGLTemplates/Itch Embed/index.html`)
- **Why 2:** a phone has 2 or 3; above 2 there is little to see and more to draw.
- **What it costs:** the time of the graphics card per frame, on this computer's built-in Intel graphics, browser acting as a phone (812 x 375), the computer busy with other work:

| Level | Before | Now |
|---|---|---|
| 01 | 2.4 ms | 4.8 ms |
| 05 | 1.8 ms | 3.8 ms |
| 06 | 1.7 ms | 4.1 ms |
| 07 | 1.7 ms | 3.6 ms |

  About double, not four times; 60 frames a second leave 16.7 ms. The game's own memory in the page is the same (96 MB); the picture itself takes some 10 to 20 MB more (worked out, not measured).
- **Checked:** at 812 x 375 with 2 dots per point and 667 x 375 with 3, with touch events: menu, story, the finger buttons (engine and arrow together), pause, Resume. Everything is in the same place and of the same size. No script measures in dots: the texts and buttons follow the height of the screen.
- **Not tested:** a real phone. If one runs slow, put 1.5 instead of 2 in that line.

## 3. Dead buttons in the Final Score (#SCORE-BUTTONS1)

- **What:** ten texts of the table (title, total time, deaths, the seven levels) were also buttons that called a method of nothing. The buttons are out; the texts are the same. (`11 - Final Score`)
- **Why:** leftovers of a copied menu. They did nothing, but every check of the scenes found ten broken buttons.
- **Checked:** all 12 scenes opened: 0 buttons without a method, 0 missing scripts, 0 missing references. The table fills with the times of the run.

## 4. The run time in the log (#DIAG-RUNTIME1)

- **What:** the line "Level 02 started (run time ...)" often said 0:00.00. Now it says the time of the run so far. Only the log was wrong, never the clock on the screen. (`CollisionHandler.cs`)
- **Checked:** web test build: after a crash at 0:07.00, "Level 01 started (run time 0:09.00, deaths 1)"; after landing at 0:24.62, "Level 02 started (run time 0:24.62, deaths 2)".

## 5. The settings file (#SETTINGS-WRITTEN1)

- **What:** Touch Controls, Vibration, Vibration Strength and Engine Vibration were not written in `StrandedInTheDepthsSettings.asset`; the game used the values of the code. Now they are written, with the same values (On, Gamepad And Phone, 1, 0.15).

## 6. Docs

- `Docs/README.md`: the fingers in the controls table, the settings of touch and vibration, the cheat sound, and what each marketing folder holds today.

## 7. The game pauses by itself on a phone (#AUTO-PAUSE1)

- **What:** on a phone or tablet, a call, another app or tab, or a locked screen: when the player comes back, the pause menu is open, as if they had pressed pause. Resume counts down its second as always. Leo said yes on 2026-12-26.
- **Why:** the game went on as soon as the page was seen again, with nobody's fingers on it.
- **Setting:** Touch > Pause When Hidden, On (default) / Off.
- **How:** the page notes that it was hidden (`Assets/Plugins/WebGL/GamePageHidden.jslib`). `UIPause.cs` asks at the very start of every frame, in every scene, and calls the same method as Esc. A hide in the logo, the menu or the story is forgotten and does not pause the next level.
- **Nothing moves on the return:** the first frame after a hide is worth a third of a second. The question comes before Unity counts that time, so the frame is worth 0. Measured with the engine and an arrow held, last frame before and first frame after:

| Level 01 | Setting Off | Setting On |
|---|---|---|
| Rocket | 0.42 units | 0 |
| Moving obstacle | 1.25 units | 0 |
| Run clock | 0.33 s | 0 |

  In Level 05 with the setting Off, that frame also burnt 3.3 of fuel; with it On, 0.
- **Fingers:** a finger that was down when the page was hidden does nothing until it touches again. The browser may never say that it was lifted, and the engine would stay on. (`TouchRocket.cs`)
- **Which devices:** what the browser calls a phone or tablet. An iPad says it is a Mac, so a Mac with fingers on its screen counts as one. A computer with a touch screen does not pause. It works with Touch Controls off too.
- **With the F2 panel open:** it pauses all the same, and the menu waits behind the panel. Closing the panel shows it.
- **A pause in the very frame of a level change** could open the next scene frozen, with no menu (Esc too). Time now runs again when the old level goes.
- **Log:** "The page was hidden", then the usual "Paused in Level 01".
- **Checked:** web test builds, 0 errors, 0 warnings, in Chrome acting as a phone (812 x 375, touch), with the page really hidden by another tab. In play and in full flight; in the count (back to the menu); already paused; two in a row; the logo and the menu before a level; the fade at four moments; the 2 seconds after a crash and after a landing at eight moments each (the menu waits, and Resume goes on to the right level); engine and arrow held, with and without the browser saying that they lifted; the setting Off; only a loss of focus (no pause). As an iPad: it pauses. As a PC (960 x 540), with and without a touch screen: it does not. The music stops and goes on where it was, and the tap on Resume wakes a sound put to sleep.
- **Not covered by a real hide:** the frame of a level change was tried with a made-up "hidden" message, because it cannot be hit by hand.

## 8. The cheat panel tried again, line by line (#CHEAT-CLOSE3, #CHEAT-HELD1, #STICK-HELD1, #WEB-START3, #CHEAT-GREY1)

The panel was fixed on 2026-12-24; the fingers, the vibration, the gamepad in the browser and the pause by itself came after. All of it was tried together. What was wrong:

| Tag | Before | Now |
|---|---|---|
| #CHEAT-CLOSE3 | A click or a finger outside closed the panel only on the left part of the screen (up to 588 of 960). Unity hides the clicks beyond the edge of the panel's area. | It closes everywhere. (`StrandedInTheDepthsCheatPanel.cs`) |
| #CHEAT-HELD1 | A key, button or stick held on the engine or on a turn while the panel closed acted at once. | It does nothing until it is let go and pressed again, in the next level too. A second finger too. (`Movement.cs`, `TouchRocket.cs`) |
| #STICK-HELD1 | Steering with the stick, or a held arrow, while the pause opened: the light left Resume at once, and A went to Main Menu or did nothing. | The keys and the gamepad wait until the stick is let go. (`MenuButtons.cs`) |
| #STICK-HELD1 | Below Main Menu the light went to the fuel gauge: no button was lit, and A did nothing. | The gauge is not a stop for the keys. It looks the same. (`Canvas.prefab`, the Slider: Navigation = None) |
| #WEB-START3 | In a browser, a Start that skipped the story and was still held opened the level paused. | It does not count until it is pressed again. (`UIPause.cs`) |
| #CHEAT-GREY1 | Finish level and Refuel could be pressed in the menus, where they only say that there is no rocket. | Grey there, in the panel and in the settings. |

- **Checked:** web test build, 0 errors, 0 warnings, in Chrome with keys, mouse, fingers and a made-up gamepad, at 960 x 540, 1920 x 1080 and 812 x 375.

## 9. Silence while the page is hidden (#WEB-SOUND3)

- **What:** with another tab or app in front, or a locked screen, the song stops. On coming back it goes on from the same second. On computers too, where the game does not pause. Leo said yes on 2026-12-26.
- **How:** the page itself stops and wakes the sound output. (`Assets/WebGLTemplates/Itch Embed/index.html`)
- **Checked:** In Chrome, with another tab really in front: the song stood at 5.9 s for the 17 seconds it was hidden, and went on from there. After four quick changes of tab it still sounds.
- **Not tested:** a real phone. If one does not wake the sound by itself, the next tap does.

## Looked at and left as it is

- **Night Mountains Lake pictures at Max Size 2048:** no scene of the build uses them, only the pack's sample scene. The moon in use, `Moon - 02.png`, is whole.
- **Clouds, Patterns and Stars (24576 x 4096 and 12288 x 2048):** six square faces in a strip. Max Size counts for one face, so 2048 is right; Unity gives 2048 x 2048 per face.
- **Terrain pictures of `mountain-race-track` with 128 / 256:** no scene of the build uses them.
- **`Osaka Studios - 15 (Logo).png`:** in use at its whole 4000 x 2400, not compressed. The 2048 in its file is an entry that is off.
- **The Final Score opened with F2 without finishing Level 01** shows the sample numbers of the scene. It cannot happen in a normal game.

## Not tested

A real phone (a real call and a locked screen too), a real gamepad, how it sounds, and Mac and Linux.

## To test (Leo)

If Unity asks about the scene, **Reload**. After a new web build:

1. On the phone, main menu: the version at the bottom right and the three icons are sharp.
2. On the phone, crash several times in a row in Level 01: the song goes on without a cut.
3. Fly Level 05 and Level 06 on the phone: they move smoothly.
4. On the phone, in Level 01, hold the engine and go to another app; come back: the pause is open, the rocket is where it was and its engine is off. Resume: one second, the music goes on, the buttons work.
5. The same with a locked screen, with a call, and in the 2 seconds after a crash.
6. On the PC browser, change tab and come back: no pause, as before.
7. Press F2 and click at the far right of the screen: the panel closes. In the pause, the same with the click over Main Menu: only the panel closes.
8. With a gamepad, push the stick down and to a side, press Start without letting go, then let go: Resume is still lit.
9. On the PC, finish the game: the Final Score looks the same, and any key goes on.

## To undo

- **Songs:** in each one, Load Type = Streaming and the PC, Mac & Linux override off.
- **Sharp picture:** in `index.html`, `config.devicePixelRatio = 1;`.
- **The pause by itself:** Touch > Pause When Hidden = Off, and a new build.
- **The cheat panel and the pause menu (section 8):** the files from git; there is no option for them.
- **The rest:** the files from git.

## No sound on an iPhone: a line under TAP TO PLAY (#WEB-SILENT1)

- **Why:** Leo heard nothing on his iPhone. It was in silent mode, which mutes web games without saying so. With it off, the game sounds.
- **Now:** on an iPhone or iPad, under TAP TO PLAY: "No sound? Turn off silent mode.", "¿No suena? Quita el modo silencio." in Spanish. On Android and on a computer it does not show.
- **Why not force the sound:** it could stop the player's own music, or play aloud where it should not.
- **File:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the page opened as a pretend iPhone: the line is there. As a pretend Android phone in two of the games: it is not. Not seen on an iPad.
