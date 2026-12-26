# Re-scaled assets (2026-12-26)

**4 pictures** of the 17 that the game shows are drawn through a `Scale` that is not 1.

One line for each picture, or for each group of pictures with the same scale. The scale is the final one: the object and all its parents. A flip (-1) does not count, nor a difference under 0.002.

- **Read:** the scenes of the build and the prefabs they use, objects switched off included, and the pictures that an animation puts on a re-scaled object.
- **Final PPU:** the PPU of the file divided by the scale. Two pictures of one game with a different final PPU have pixels of a different size. It does not apply to the interface.
- **Not in the list:** 3D models, particles, text, the scale of the outermost Canvas, scales and pictures set by code while the game runs, and interface pictures whose size is changed with Width and Height and not with `Scale`.
- **To fix one:** export the picture at the size it is shown, or change its Pixels Per Unit, and put the `Scale` back to 1.
- **State:** a list only. Nothing in the game was changed.

It takes the place of `Transform-Scale-Audit-2026-12-18.md`, which was listed by object.

## Scale with decimals (pixels of different sizes): 4

| Picture | Scale (x, y) | PPU → final PPU | Times | Where | Set in |
|---|---|---|---|---|---|
| `UI/Pause Button - 01 (Normal).png` (off at the start) | 3.122 x 3.122 |  | 21 | `03 - Level 01`: `Canvas/Pause Menu/Restart Level Button` and 2 more; `04 - Level 02`: `Canvas/Pause Menu/Restart Level Button` and 2 more; `05 - Level 03`: `Canvas/Pause Menu/Restart Level Button` and 2 more; `06 - Level 04`: `Canvas/Pause Menu/Restart Level Button` and 2 more; 3 more files | Main Menu Button, Restart Level Button, Resume Button |
| `Fuel Icon.png` | 0.625 x 0.625 | 100 → 160 | 19 | `06 - Level 04`: `Fuel`; `07 - Level 05`: `Fuel 001` and 1 more; `08 - Level 06`: `Fuel 008` and 7 more; `09 - Level 07`: `Fuel 001` and 7 more | Fuel |
| `Front.png` | 2.409 x 2.409 |  | 1 | `01 - Main Menu`: `Canvas/Background` | Background |
| `Night Mountains Lake/Moon - 02.png` | 4.089 x 4.089 | 100 → 24.5 | 1 | `09 - Level 07`: `Moon` | Moon |
