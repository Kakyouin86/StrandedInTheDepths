# Changelog 2026-12-28: the phone upright, the loading bar, no hover sound with fingers, and more speed; the F2 panel without capitals

The version is the same. Nothing was published.

## The phone held upright: the buttons no longer pile up (#TOUCH-UPRIGHT1)

- **Seen by Leo on his iPhone:** with the phone upright the finger buttons were on top of each other.
- **Why:** they kept the size of a phone lying down, on a screen half as wide.
- **Now:** they go on the black under the picture, the left ones at the left and the right ones at the right, as big as fits without touching each other.
- **Where:** `GameTouchFit.cs` (the same file in every game that has it).
- **Lying down:** the same as before.
- **Checked:** the web build at 402 x 700 (upright) and 750 x 292 (lying down): nothing over the picture, nothing over another button.

## More speed on phones (#HUD-RATE1, HDR)

- **Seen by Leo on his iPhone:** much better, but still a few stops.
- **The clock and the fuel:** with fingers the clock's text changes ten times a second and not on every frame (it shows the exact time when it stops), and the fuel gauge is drawn again only when it moved enough to be seen. Each change draws the whole HUD again.
- **The picture goes straight to the screen:** in the browser each frame was drawn on a second picture (HDR) and then copied. Now it is not. Web only.
- **Where:** `Timer.cs`, `FuelSystem.cs`; Graphics > Tier Settings > Web > Use HDR off.
- **Checked:** the main menu and Level 01, before and after, side by side: the same picture.
- **To undo:** Use HDR on in the three web tiers.

## The loading bar only goes forward (#WEB-BAR1)

- **Seen by Leo in every game:** under the Unity logo the bar loaded twice, or loaded and then went back.
- **Why:** Unity's own number counts files, not their size: it jumped, waited a long time near 60 %, and could go back when another file started.
- **Now:** the bar follows the bytes that arrive (85 % of it) and goes on, slower and slower, while the game starts. It never goes back.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the bar recorded frame by frame in one game of each kind of page: never one step back.

## With fingers the menus no longer make the hover sound (#FINGER-HOVER1)

- **Seen by Leo on his iPhone:** the hover sound played several times under a finger.
- **Why:** a finger that slides or taps enters every button it passes, as a mouse does.
- **Now:** with fingers the hover sound is silent; the press sound stays. With a mouse, keys or a gamepad nothing changed.
- **Where:** `GameFingerHover.cs` (new, the same file in every game that has it), used by `MenuSocialLink.cs` and `MenuButtons.cs`.

## The closed cheat panel costs nothing (#GUI-OPEN1)

- **Why:** Unity prepares a panel of this kind twice a frame, also when it is closed. On a phone that time counts.
- **Now:** the panel is drawn by a small component that is on only while it is open.
- **Where:** `GameOpenPanel.cs` (new, the same file in every game that has it) and `StrandedInTheDepthsCheatPanel.cs`.

## The F2 panel without shouting (#F2-CAPS1)

- **Before:** the titles were turned into capitals by the code, and some switches were typed in capitals to stand out.
- **Now:** titles and switches are written like the rest of the game: "No damage: On".
- **Checked:** only the texts changed in the code. The names of the keys stay as they are.
