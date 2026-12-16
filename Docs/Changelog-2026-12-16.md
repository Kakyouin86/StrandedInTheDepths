# Stranded In The Depths: changelog 2026-12-16

## Next commit: GitHub Desktop

**Summary**

```
Project at the root of the repo; console clean (#CONSOLE-CLEAN1); shared fonts (#FONTS-SYNC2); marketing; build tool (#BUILD-ALL11)
```

**Description**

```
PROJECT: from Stranded In The Depths/ to the root of the repo. Same files. Visual Studio Editor package 2.0.17 > 2.0.23.

CONSOLE (#CONSOLE-CLEAN1): 1 red and 9 yellow on the first opening > 0.
- SpeedTree materials regenerated.
- Music.cs / Music05.cs: unused variable out, same behaviour. LightBeams: two old Unity calls updated.
- LightBeams demos and the Night Mountains sample scene: repaired, moved to Not Used (same GUIDs).
- Light bakes of an older Unity: kept in Not Used, in a folder Unity does not read.
Nothing deleted. No scene of the game changed.

FONTS (#FONTS-SYNC2): the 107 fonts of the shared set, the same files as in every project. In use: Astron Boy, Astron Boy Video and Pixelnauts (the font and its atlas). The other 104 are in Assets/Fonts/Not Used, with "(Not Used)" in the name.
MARKETING: new Marketing folder: itch.io page, cover (with and without the studio logo), screenshots and the help text for Mac.
BUILD TOOL (#BUILD-ALL11): Tools > Build: Windows, Mac, Linux and Web, one by one or all in a row, each with its zip. The Mac build carries the help text for "the app is damaged". The same file as in every project; this game's values in SharedToolsProject.cs. Editor only: nothing of it goes in the game.

Docs/Revision-Console-Cleanup-2026-12-16.md
```

## Fonts (#FONTS-SYNC2)

- The 54 fonts here were the same as in the shared set, except **Chunkfive**: the one here was older, without "¡". It is now the newer one (same GUID).
- 51 fonts and 56 text atlases that nothing uses moved to `Assets/Fonts/Not Used/` with "(Not Used)" in the name, same GUIDs. Astron Boy Italic and Wonder are there too: they are only the reserve of the two in use, and that link still works.
- 53 fonts of the shared set are new here.
- Every font is the newest one there is: the set comes from the newest projects, compared by content. Licences in `Assets/Fonts/Licenses`. Playlist is (c) 2016 Artimasa and some others have no licence file: check a font before using it in a build. "(Not Used)" fonts go in no build, except Astron Boy Italic and Wonder (the reserve above), as before.
- **Checked:** a copy opened from scratch with the fonts in it, every scene opened: no red, no yellow, and every text of the game has its font. The project is the same as that copy, with no GUID lost or repeated, and the scenes of the build are the same as in the last commit.
- **To undo:** see the Revision doc ("If something fails"); the new files are in `Assets/Fonts`.

## Marketing

`Marketing/` is this game's own copy of the material of its itch.io page: itch.io page, cover (with and without the studio logo), screenshots and the help text for Mac. When the page changes, change it here first.

## Build tool (#BUILD-ALL11)

- **Tools > Build**, the last section of the menu: All Platforms, or one of Windows, Mac, Linux, Web. A window asks for name, version, platforms, zip and output folder. Here: "Stranded In The Depths", version 2.0, the enabled scenes of Build Settings, output in `Builds/` (git ignores it).
- **Mac:** "Mac Users - How To Solve Unity Export Errors (Grant Permissions).txt" goes next to the .app, also inside the zip.
- **Files:** `Assets/Scripts/Editor/BuildAllPlatformsTools.cs` is shared, the same file in every project: never edit it here only. `SharedToolsProject.cs`, next to it, has this game's values.
- **Checked:** the four builds made in a copy of the project: 0 errors, 0 warnings, zips read back whole (82 / 92 / 97 / 59 MB), Mac text in its zip. The builds changed no file of the project. The builds were not played.
- **If a zip fails with "Could not find a part of the path":** the output folder is too deep (Windows stops at 259 characters a file). It happened once, in the test copy, which sat in a very long folder; with a short one it worked. In `C:\Leo\Repos` the longest is 207.
- **Yellow warnings** "scheduled for reimport during the Refresh loop" for fonts, when Unity switches to or from Web, are a Unity 2020 bug: harmless.
- **To undo:** delete `Assets/Scripts/Editor` and its `.meta`.

## To test (Leo)

1. Open Stranded alone. Console: no red, no yellow.
2. Play from the Main Menu to Level 05 and back: the music plays, stops on pause, changes at Level 05, and never plays twice.

The texts of the menu and of the game look as always.

Tools > Build: for Windows: the window shows "Stranded In The Depths" and 2.0; the build opens and plays.
