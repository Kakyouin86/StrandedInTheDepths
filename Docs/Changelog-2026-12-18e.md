# Stranded In The Depths: changelog 2026-12-18e, missing references and animations check (#STRANDED-FONTREF1, #TOOLS-ANIM1)

### Summary
```
Missing references and animations checked in the whole project: nothing broken reaches the build; Pixelnauts Font finds its .ttf again (#STRANDED-FONTREF1); audit_animators no longer stops on an old controller (#TOOLS-ANIM1)
```

### Description
```
PIXELNAUTS FONT (#STRANDED-FONTREF1). The TMP font asset (Static atlas, the game's font) pointed its source font at a GUID that no longer exists (the .ttf came in again with a new GUID on 2026-12-14, #FONTS-SYNC2). It now points at Assets/Fonts/Pixelnauts Font.ttf (same font, family "PortalnautsDefau"). Editor only: the game already drew with the baked atlas; this is what lets the atlas be regenerated.
TOOLS (#TOOLS-ANIM1). Tools/audit_animators.py stopped with an error on _LightBeams' ThirdPersonAnimatorController (an old controller whose transitions point at a state in another file). It now reads those too. Same file in every project.
```

### Checked (2026-12-18, read-only scans of every YAML file, Unity closed)
- **Missing references (dead GUIDs) in what the build uses** (the 12 build scenes, Resources, Project Settings, followed asset by asset): only leftovers that do nothing. Sky 01 and Sky 04 keep 16 old texture slots each that the Polyverse Skies shader no longer has; TMP's Bangers SDF Logo material (Examples, inside Resources) keeps 2.
- **Missing scripts in the build:** none. The TMP Examples scenes list "missing" UI scripts by the old UnityEngine.UI.dll GUIDs; Unity maps those itself, and those scenes are not in the build.
- **Sprites / sub-assets that point at an ID no longer in their file:** none outside Not Used.
- **Broken references inside a scene or prefab:** none.
- **Animations:** the clips' paths match the objects under their Animator; no animation event calls a method that does not exist. Player Rocket has an Animator with no controller (does nothing; left as is).
- **Not Used:** nothing the build uses lives in a Not Used folder. The dead references found are inside Not Used (fonts' source .ttf, Snowy Rock / Stylize Snow materials, Level XX) and in _LightBeams' demo (PRIMARY prefab, ThirdPersonAnimatorController, Scene1), none of them in the build. All kept (backups).
- **Tools:** the shared Editor tools and the Diagnostics pair are the same files as the source project's; SharedToolsProject.cs declares the same members.

### If something fails
- The Pixelnauts atlas shows a wrong font when regenerated: put m_SourceFontFile_EditorRef back to guid b2fd7055df9d28d4e9e51ad10766889f (dead) and pick the .ttf in the Font Asset Inspector.
