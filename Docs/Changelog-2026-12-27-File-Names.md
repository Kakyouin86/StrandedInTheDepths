# Changelog 2026-12-27: one file, one name (#ONE-NAME1)

The same file now has the same name in every place where Leo keeps it. 8 files renamed here, each with its `.meta`: same contents, same GUID, so every scene and prefab keeps it.

| Before | Now |
|---|---|
| `Assets/UI/Not Used/UI_Buttons_1_Normal (Not Used).png` | `UI - 01 (Not Used).png` |
| `Assets/UI/Not Used/UI_Buttons_2_Highlighted (Not Used).png` | `UI - 02 (Not Used).png` |
| `Assets/UI/Not Used/UI_Buttons_3_Pressed (Not Used).png` | `UI - 03 (Not Used).png` |
| `Assets/UI/Not Used/UI_Panel.png` | `UI - 04.png` |
| `Assets/AVGN 01 (Not Used).png` | `AVGN - 01 (Not Used).png` |
| `Assets/AVGN 02 (Not Used).png` | `AVGN - 02 (Not Used).png` |
| `Assets/Textures/Not Used/Vol_22_4_Normal.png` | `Suelo Nieve 01 Normal Map.png` |
| `Assets/Textures/Not Used/Vol_22_4_Base_Color.png` | `Suelo Nieve 01 Superficie.png` |

- **Checked:** contents and GUID of each file before and after; no GUID of the last commit is missing; no scene, prefab or script asks for an old name. Opened in Unity on a copy: it imports with 0 errors and every GUID stays.
- **To undo:** rename back, file and `.meta` together.
