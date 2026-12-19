# Stranded In The Depths: changelog 2026-12-18, test buttons under their own settings (#SETTINGS-TEST-PLACE1)

Leo, 2026-12-18: "por que eso lo pones TAN abajo cuando los cheats estan arriba? no tiene sentido".

- **Settings Inspector:** "Test the cheat sound" was drawn after every field, at the bottom, far from Cheat Sound (at the top). The Inspector now draws the fields one by one (same headers, tooltips and sliders as before) and puts each test button right under the field it tests: "Test the cheat sound" under Cheat Sound Clips, and "Test the fade" under Level Darkness (it was also at the bottom).
- **Files:** `Assets/Scripts/Editor/StrandedInTheDepthsSettingsEditor.cs` (DrawFieldsWithTests). Editor only; nothing in the game changes.
- **If it fails:** a field missing or drawn twice in Settings → put back `DrawDefaultInspector()` and the test calls after it.
- **Checked:** MSBuild of the Editor assembly, 0 errors. Not seen in Unity yet.
