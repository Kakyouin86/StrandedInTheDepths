# Changelog 2026-12-27: two fingers at once, the buttons at the edge and the phone page in seven languages, and speed on phones

From the first try on a real iPhone. The version is the same. Nothing was published.

## Two fingers: lifting one released the other too (#TOUCH-LIFT1)

- **Seen by Leo on his iPhone:** with two buttons held, lifting one finger released both.
- **Tried first, not enough:** Safari hands over the same finger object every time, and Unity 2020 leaves a mark on it. The page now gives Unity a clean copy. It cured the error in Chrome on the computer; on the real iPhone it went on.
- **Now:** the game no longer asks Unity for its fingers. It takes them straight from the browser, which reports them right on the iPhone (recorded there). Menus still use Unity's.
- **Where:** `GameFingers.cs` and `Assets/Plugins/WebGL/GameFingers.jslib` (new, the same files in every game that needs them), used by `TouchRocket.cs` and `StrandedVibration.cs`; and the page, `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** the web build, left and engine together, left lifted first: the engine goes on. Confirmed by Leo on his iPhone, 2026-12-27.
- **To undo:** use `Input.touchCount` and `Input.GetTouch` again in place of `GameFingers`.

## The finger buttons at the edge of the screen (#TOUCH-EDGES1)

- **Why:** a phone is wider than the game's picture. The buttons sat on the picture with black space to spare beside them.
- **Now:** they go on the black bars, at the edge, a little smaller if the bar is narrow (never under three quarters). On a screen without bars they stay where they were.
- **Where:** `GameTouchFit.cs` (new, the same file in every game that has it) and `TouchRocket.cs`.
- **Checked:** the web build at 750 x 292: whole, inside the bars, nothing over the picture.

## Bigger arrows (#TOUCH-BIG1)

- The two arrows are bigger, and each thumb has its whole side of the screen: the finger no longer has to hit the drawing.
- **Where:** `TouchRocket.cs`. **Checked:** the size OK by Leo.

## The rocks are drawn together and the shadows cost less (#STATIC-WEB1, #SHADOW-WEB1)

- **Why:** Leo's iPhone played at 25 to 28 pictures a second.
- **Now:** the still rocks go to the graphics card in groups, and the shadows are painted without the two extra passes over the whole picture. Web only.
- **Where:** Player Settings > Web > Static Batching on; Graphics > Tier Settings > Web > Cascaded Shadows off.
- **Checked:** orders to the graphics card in each frame: Level 01 from 2,131 to 1,456, Level 07 from 1,616 to 1,216. Photos of both levels before and after: the same.
- **To undo:** those two settings.

## Less work for the phone in the dust storm (#DUST-SORT1)

- **Now:** the grains of the dust storm are no longer put in order of distance in every frame. **Since 2026-12-29 only on a phone (#DUST-SORT2, `TouchRocket.cs`);** the scenes are as before.
- **Where:** Level 03 to Level 07, Particle System Dust Storm > Renderer > Sort Mode: None (it was By Distance).
- **Checked:** photos of Level 07 before and after: the same.

## Two details of the phone (#TOUCH-BIG1, #TOUCH1)

- **The right arrow covered the top of the fuel can:** the two arrows are 34 units higher, just above it.
- **The story screen left a hole after the yellow line:** it now says "CONTROLS? THE BUTTONS ON YOUR SCREEN.", as long as the line about the keys.
- **Where:** `TouchRocket.cs`; `Controls Text` in `02 - PreLoad`.

## Less work for the phone, the same in every game (#DIAG-PHONE1, #STUTTER-CAP1)

- **Diagnostics:** the [Diag] lines are no longer written in the browser of a phone, where nobody can read them and each one costs time. The Editor, the PC, the Mac and the web page on a computer keep them all. Errors are written everywhere.
- **After a stutter:** the game catches up 0.1 s at most (it was 0.33 s). One long frame no longer brings a second one behind it, with up to 16 steps of physics in it. **Since 2026-12-29 only on a phone (#STUTTER-CAP2):** `GamePhonePace.cs`; the Project Settings are the ones of always.
- **Where:** `GameDiagnosticsSettings.cs` (the same file in every project) and Project Settings > Time > Maximum Allowed Timestep.

## The texts of the tap screen, in the phone's language (#WEB-DESKTOP1, #WEB-LANG1)

- **Now:** under TAP TO PLAY a line says the game was designed for desktop first and plays best on a computer. That line, TAP TO PLAY and the silent mode line come in the language of the phone: Spanish, Portuguese, French, German, Italian or Japanese. Any other language: English.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the page opened as a pretend phone of 750 x 292 (the size Leo's iPhone gives). The seven languages, one in each of the eight games that play on phones, and a phone in Chinese, which shows English.
