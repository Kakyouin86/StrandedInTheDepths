# Stranded In The Depths: console cleanup (#CONSOLE-CLEAN1, 2026-12-16)

Leo opened the game and saw red and yellow messages that got lost. All but two came from packs and demo scenes; those two are unused variables in the game's own code.

**Rule:** nothing is deleted. What the game does not use goes to a `Not Used` folder next to where it was, with "(Not Used)" in its name and the same GUID. What is broken is repaired, because a missing script gives its red error inside `Not Used` too. The fonts are in `Changelog-2026-12-16.md` (#FONTS-SYNC2).

## What was wrong and what was done

| # | Message | Cause | Done |
|---|---|---|---|
| 1 | Red: "SpeedTree materials need to be regenerated" | The tree of `mountain-race-track`, imported by an older Unity | Regenerated: 12 materials, the settings of two textures and the tree's `.meta`. **Not moved:** the pack's terrain (`nia New Terrain`) uses it. No scene of the build does |
| 2 | Yellow x2: "The field 'Music.NotFirst' is assigned but its value is never used" (and `Music05`) | A variable nobody read, and the loop that only wrote it | Both taken out of `Scripts/Music.cs` and `Scripts/Music05.cs`. The music works as before |
| 3 | Yellow x2: 'supportsImageEffects' / 'supportsRenderTextures' is obsolete | `_LightBeams/Scripts/other/PostEffectsBase.cs` asked something Unity always answers yes | The question taken out |
| 4 | Yellow x3: 'ColorPickerHDRConfig' is obsolete | `_LightBeams/Scripts/Editor/LightBeamColorEditor.cs` (editor only) | Changed to the version Unity uses now |
| 5 | Yellow: "Lighting data asset ... is incompatible with the current Unity version" | Light bakes of the 4 demo scenes of `_LightBeams`, from an older Unity. They cannot be converted | `_LightBeams/Scenes` moved to `_LightBeams/Not Used/Scenes (Not Used)/`; the 4 files kept in `Old Lighting (Not Used)~`, and the scenes no longer ask for them |
| 6 | Red when opening them: "Component GUI Layer in Main Camera ... is no longer available" | Those 4 scenes and `Night Mointains Lake/Sample Scene` have a component Unity removed | Opened and saved without it. The Sample Scene moved to `Night Mointains Lake/Not Used/` |

- The materials, shaders and textures of `_LightBeams` stay where they were: the levels use them.
- **Without their bake, the 4 LightBeams demos look different** (no baked light). To have it again: open the scene, Window > Rendering > Lighting > Generate Lighting.
- **Folders that end in `~`:** Unity does not read them, so they do not show in the Project window and give no message. The files are there, in Explorer and in git.

## How it was checked

The errors of the first opening were lost: the three games were open at once and Unity writes one `Editor.log` for all. So each game was copied apart and opened from scratch (no `Library`, Unity 2020.3.27f1, command line), reading the Console after the import and after opening every scene.

| | Before | After |
|---|---|---|
| Red on the first opening | 1 | 0 |
| Yellow on the first opening | 9 | 0 |
| Opening every scene (52 scenes) | more, only in pack demos | 0 |
| Missing scripts, scenes and prefabs | 0 | 0 |

- The 12 scenes of the build gave no message before or after, and use no file of a `Not Used` folder.
- The project was then compared with the tested copy: the same files. No file and no GUID lost, none repeated.
- **Not checked:** playing the game. The builds are in `Changelog-2026-12-16.md` (#BUILD-ALL11).

## The project moved to the root of the repo

Before, the Unity project was in `Stranded In The Depths/`; now `Assets`, `Packages` and `ProjectSettings` are at the root. GitHub Desktop shows it as hundreds of files deleted and added until it is committed. Compared file by file with `8e13c49`: 2212 files, none missing, all the same except `Packages/manifest.json` and `packages-lock.json` (Visual Studio Editor package 2.0.17 > 2.0.23, editor only).

## If something fails

Every file as it was before is in the last commit (`8e13c49`, "v2.0"), under the old folder `Stranded In The Depths/`. To bring one back:

```
git show "8e13c49:Stranded In The Depths/Assets/<path>" > "Assets/<path>"
```

For one that moved, bring its `.meta` back too and delete the copy in `Not Used`: two files with the same GUID make Unity give a new one to one of them.
