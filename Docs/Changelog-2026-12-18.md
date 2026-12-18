# Stranded In The Depths: changelog 2026-12-18, screen shape (#SCREEN-SHAPE1, #UI-EXPAND1); leaving the level is a crash (#STRANDED-ESCAPE1)

### Summary
```
Screen shape: the same 16:9 picture on every screen, black bars where it does not fit (Settings > Screen Shape); every canvas on Expand; single instance (#SCREEN-SHAPE1). Levels 06 and 07: flying out of the level is a crash, the rocket no longer falls for good (#STRANDED-ESCAPE1)
```

### Description
```
SCREEN (#SCREEN-SHAPE1). A narrower screen (16:10 laptop, 4:3, the 960x600 web frame) cut the sides of the picture. New GameScreenShape (creates itself in Play): every camera draws the 16:9 picture, black bars where the screen does not fit. Settings > Screen Shape: Keep 16x9 Picture / Exact 16x9 (default here) / Fill Screen (as before). Live in Play; every change in the diagnostics log.
CANVASES (#UI-EXPAND1). Every canvas on Expand: identical at 16:9, never cut on another shape.
PLAYER SETTINGS. Force Single Instance on, as the other games.
ESCAPES (#STRANDED-ESCAPE1). Levels 06 and 07 are open near the landing pad, with no floor under the openings: the rocket flew out and fell for good. Now leaving the level (out of everything the camera can show, plus Settings > Levels > Out Of Level Margin) is a crash: one death, the level again. Settings > Levels > Out Of Level = Nothing brings v2.0 back. The 2026-12-17 revision said the levels were closed: corrected there.
Before/after screenshots: Docs/Screenshots/Screen-Shape-2026-12-18. Details and how to undo: Docs/Revision-Screen-Shape-2026-12-18.md.
```
