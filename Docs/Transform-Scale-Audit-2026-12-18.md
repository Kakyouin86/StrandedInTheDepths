# Stranded in the Depths - Transform Scale Audit (2026-12-18)

Every object below draws pixel art (sprite, UI image, text, tilemap, particles) through a Transform whose scale is not 1 (flips to -1 are fine and not listed). The scale is listed where it is AUTHORED: the scene or prefab that holds it, or the prefab override in a scene. A scaled parent is listed once and "Draws" shows what it carries underneath.

Categories, worst first:

1. **Fractional scale** - the art is resampled; pixels come out uneven (some 1 px, some 2 px) or squashed. Fix first.
2. **Integer scale** (x2, x3) - pixels stay square but bigger than the rest of the game (mixels).
3. **Particles** - a scaled particle system scales its particles when its Scaling Mode is Hierarchy or Local (shown in "Draws"); the pixels of the particle texture grow or shrink. Shape mode only moves the emitter and is filed under 4.
4. **Text / solid colour / no sprite** - no sprite art underneath (plain colour, text, or a renderer without a sprite); matters for pixel fonts.
5. **Zero** - hidden at rest, grown by an animation or code (pop-ins). Runtime scaling, review case by case.
6. **World-space canvas** - the canvas scale is its pixels-per-unit; expected, listed for completeness.

How to fix without scaling: re-export the sprite at the size it is shown, or change the sprite's **Pixels Per Unit**, or use the Sprite Renderer / Image **Draw Mode Sliced or Tiled** with a Size for stretchable pieces (roads, frames, bars).

Watch for **compensation**: a parent scaled up and a child scaled down (or the reverse) so the art "looks right". Both rows are listed; the real size is the product, and it almost never lands on whole pixels.

Reading the tables:

- **Where = Transform**: a plain object of that scene/prefab. Fix it right there.
- **Where = prefab override of X**: the prefab X is fine; this scene changed the scale of its copy. Fix in the scene (right-click Scale > Revert), the prefab is not touched.
- **Where = Transform, added inside an instance of X**: an object added by hand under a copy of prefab X in this scene.
- **Prefab sections** say which scenes reference the prefab (directly, or through another prefab). Fixing the prefab fixes all of them.
- **Draws**: the sprites under the scaled object; `[Sliced]`/`[Tiled]` = draw mode, `[renderer off]` = renderer disabled in the asset (may be switched on by code), `prefab X` = a prefab instance underneath, `particles (mode)` = particle scaling mode.

Source: read-only scan of the .unity / .prefab / .anim YAML (2026-12-18). Nothing in the game was changed.

## Highlights (read this first)

- `Moon` at **4.09**.
- `Canvas/Image` (`Front.png`) at **2.41**.
- Pause menu buttons (`Main Menu`, `Restart Level`, `Resume`) at **3.12**.
- `Fuel` (`Fuel Icon.png`) at **0.63**.
- Most other rows are category 4 (text / plain colour) or particles; the 3D models are not part of this audit.

## Summary (scenes + prefabs, backups excluded)

| Category | Objects |
|---|---|
| Fractional scale (pixels squashed / stretched unevenly) | 6 |
| Particles (particle size follows the scale) | 7 |
| Text / solid colour / renderer with no sprite | 31 |

Third-party packages (Adventure Creator, Rewired, Corgi, ...) were skipped: 114 hits there.

`(*)` = several objects with the same name pattern (numbered copies) grouped in one row.

## Scenes in the build

### `Assets/Scenes/01 - Main Menu.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Canvas/Image` | 1 | 2.4092, 2.4092 | Front.png | Transform |
| 4 | `Canvas/New Game` | 1 | 3.1563, 3.1563 | none [Sliced] | Transform |
| 4 | `Canvas/Quit` | 1 | 3.1563, 3.1563 | none [Sliced] | Transform |
| 4 | `Canvas/Title` | 1 | 9.5004, 9.5004 | none [Sliced] | Transform |
| 4 | `Canvas/New Game/Text` | 1 | 0.1755, 0.1755 | UI Text x1 | Transform |
| 4 | `Canvas/Quit/Text` | 1 | 0.1755, 0.1755 | UI Text x1 | Transform |
| 4 | `Canvas/Title/Text` | 1 | 0.0758, 0.0758 | UI Text x1 | Transform |

### `Assets/Scenes/02 - PreLoad.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 4 | `Canvas/Text (TMP) (*)` | 2 | 2.8654, 2.8654 | UI TMP text x1 | Transform |
| 4 | `Canvas/YOU ARE TRAPPED` | 1 | 1.3195, 1.3195 | UI Text x1 | Transform |

### `Assets/Scenes/08 - Level 06.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 3 | `Player Rocket` | 1 | 0.25, 0.25 | particles (Local) | prefab override of `Assets/Player Rocket.prefab` |
| 4 | `Particle System Dust Storm` | 1 | 1, 5.2481 | particles (Shape) | Transform |

### `Assets/Scenes/09 - Level 07.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Moon` | 1 | 4.0893, 4.0893 | Moon.png | Transform |
| 3 | `Player Rocket` | 1 | 0.25, 0.25 | particles (Local) | prefab override of `Assets/Player Rocket.prefab` |
| 4 | `Particle System Dust Storm` | 1 | 1, 5.2481 | particles (Shape) | Transform |

### `Assets/Scenes/10 - Credits.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 4 | `Canvas/Button` | 1 | 1.9594, 1.9594 | none [Sliced] [renderer off], none [renderer off] | Transform |
| 4 | `Canvas/CREATED BY` | 1 | 1.0043, 1.0043 | UI Text x1 | Transform |
| 4 | `Canvas/SOUNDTRACK` | 1 | 1.5621, 1.5621 | UI Text x1 | Transform |
| 4 | `Canvas/SOUNDTRACK DETAILS` | 1 | 1.0056, 1.0056 | UI Text x1 | Transform |
| 4 | `Canvas/SPECIAL THANKS` | 1 | 1.5621, 1.5621 | UI Text x1 | Transform |
| 4 | `Canvas/THANK YOU FOR PLAYING` | 1 | 1.5621, 1.5621 | UI Text x1 | Transform |
| 4 | `Canvas/TUTORS` | 1 | 1.0056, 1.0056 | UI Text x1 | Transform |

### `Assets/Scenes/11 - Final Score.unity`

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 3 | `Explosion Particles` | 1 | 0.25, 0.25 | particles (Local) | Transform |
| 3 | `Success Particles` | 1 | 0.25, 0.25 | particles (Local) | Transform |
| 4 | `Canvas/Level (*)` | 7 | 1.0875, 1.0875 | none [Sliced] | Transform |
| 4 | `Canvas/Title Total` | 1 | 2.8162, 2.8162 | none [Sliced] | Transform |
| 4 | `Canvas/Total Deaths` | 1 | 1.3792, 1.3792 | none [Sliced] | Transform |
| 4 | `Canvas/Total Time` | 1 | 1.3792, 1.3792 | none [Sliced] | Transform |

## Prefabs

### `Assets/Canvas.prefab`

Referenced in scenes: 03 - Level 01 (build), 04 - Level 02 (build), 05 - Level 03 (build), 06 - Level 04 (build), 07 - Level 05 (build), 08 - Level 06 (build), 09 - Level 07 (build).

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Canvas/Pause Menu/Main Menu Button` | 1 | 3.1223, 3.1223 | UI_Buttons_1_Normal.png [Sliced] | Transform |
| 1 | `Canvas/Pause Menu/Restart Level Button` | 1 | 3.1223, 3.1223 | UI_Buttons_1_Normal.png [Sliced] | Transform |
| 1 | `Canvas/Pause Menu/Resume Button` | 1 | 3.1223, 3.1223 | UI_Buttons_1_Normal.png [Sliced] | Transform |
| 4 | `Canvas/Pause Menu/Main Menu Button/Text` | 1 | 0.0837, 0.0837 | UI Text x1 | Transform |
| 4 | `Canvas/Pause Menu/Restart Level Button/Text` | 1 | 0.0837, 0.0837 | UI Text x1 | Transform |
| 4 | `Canvas/Pause Menu/Resume Button/Text` | 1 | 0.0837, 0.0837 | UI Text x1 | Transform |

### `Assets/Fuel.prefab`

Referenced in scenes: 06 - Level 04 (build), 07 - Level 05 (build), 08 - Level 06 (build), 09 - Level 07 (build).

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 1 | `Fuel` | 1 | 0.6255, 0.6255 | Fuel Icon.png | Transform |

### `Assets/Particle System Flying Stuff.prefab`

Referenced in scenes: 03 - Level 01 (build), 04 - Level 02 (build), 05 - Level 03 (build), 06 - Level 04 (build), 07 - Level 05 (build), 08 - Level 06 (build), 09 - Level 07 (build).

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 3 | `Particle System Flying Stuff` | 1 | 6.9277, 6.9277 | particles (Local) | Transform |

### `Assets/Player Rocket.prefab`

Referenced in scenes: 03 - Level 01 (build), 04 - Level 02 (build), 05 - Level 03 (build), 06 - Level 04 (build), 07 - Level 05 (build), 08 - Level 06 (build), 09 - Level 07 (build).

| Cat | Object | Count | Scale (x, y) | Draws | Where |
|---|---|---|---|---|---|
| 3 | `Player Rocket` | 1 | 0.25, 0.25 | particles (Local) | Transform |
| 3 | `Player Rocket/Engine` | 1 | 1.5726, 1.5726 | particles (Local) | Transform |
