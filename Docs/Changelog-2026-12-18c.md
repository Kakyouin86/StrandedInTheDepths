# Stranded In The Depths: changelog 2026-12-18c, second review: whole game (#STRANDED-FUELCAN1, #STRANDED-PADFUEL1, #STRANDED-PERF1)

### Summary
```
Second review, the whole game: a fuel can counts once (#STRANDED-FUELCAN1), the launch pad keeps filling the tank while the rocket rests on it (#STRANDED-PADFUEL1), no log line every frame in Levels 05-07 and no material leak (#STRANDED-PERF1)
```

### Description
```
FUEL CAN (#STRANDED-FUELCAN1). The rocket has 5 colliders (body, bulb, three capsules); each one that entered a can in the same frame got its own pick-up before the can was gone (Destroy waits for the end of the frame): one can gave +60 to +150 instead of +30. The can's collider now goes off at the first one.
LAUNCH PAD (#STRANDED-PADFUEL1). The pad only filled the tank when the touch began. Out of fuel and upside down on the pad (A / D still turn it, Space only pushes into the pad), the rocket stayed there for good: the pad never crashes it, so the only way out was Pause > Restart (in Level 01 that is a new run). New Settings > Levels > Launch Pad Refuel: While Touching (default) = the tank keeps filling while the rocket rests on the pad; On Touch Only = as v2.0.
PERFORMANCE (#STRANDED-PERF1). The Frost effect (Levels 05-07) wrote a Debug.Log line every frame, in the Editor too; removed. Its material was never destroyed (one more on every load of those levels); destroyed with the effect now.
```

### Not changed (for Leo, all optional)
- **Landing pad:** any touch finishes the level, also from the side, at full speed or upside down. A rule "upright and slow, or it is a crash" could go behind a setting.
- **Pause > Restart Level** in Level 02+ counts no death (a free retry).
- **Performance of the web build** (the most likely costs first): the rocket's spot light has soft realtime shadows (range 60) on every rock and cliff; the web build starts on quality High (soft shadows); Dust Storm / Flying Stuff particles (about 2,500 and 1,900 alive, 3,750 in Level 07, Prewarm on); the timer text rebuilds the HUD every frame. Options: Spotlight1 to Hard shadows, web default quality Medium, lower particle caps.
- **Moving obstacles** (Oscillator) move by Transform, not physics; at a low frame rate a fast one can jump a long way in one frame.
- Small leftovers: a disabled second AudioListener in PreLoad / Credits / Final Score, unused particles in Final Score, unused fields in SceneMan and DestroyPrefs.

### If something fails
- Fuel: the can (#STRANDED-FUELCAN1) and the pad (#STRANDED-PADFUEL1) are in `FuelSystem.cs`; Settings > Levels > Launch Pad Refuel = On Touch Only brings the pad of v2.0 back.
- Compiled with Unity 2020.3.49f1's compiler, 0 errors. **Not played yet.**
