# Stranded In The Depths: changelog 2026-12-18f, the checkers skip two broken demo prefabs of the light-beam pack (#STRANDED-LIGHTBEAMS-SKIP1)

### Summary
```
Missing Reference Checker: the light-beam pack's two demo prefabs (PRIMARY, CeilingLightBeam) are skipped; their broken beam mesh filled the Console on every Play (#STRANDED-LIGHTBEAMS-SKIP1)
```

### Description
```
LIGHT-BEAM DEMO PREFABS (#STRANDED-LIGHTBEAMS-SKIP1). Leo pasted the Console of a Play: about 25 yellow "[MissingReferenceChecker] Missing reference: MeshFilter.m_Mesh" lines on Assets/_LightBeams/Prefabs/PRIMARY.prefab (LIGHTS_BEAMS/LightBeam, CeilingLightBeam) and CeilingLightBeam.prefab, plus one MeshCollider.m_Material on PRIMARY/ENV/halls. The mesh they ask for is Cone1.fbx's, which came broken in the pack. No scene uses either prefab, and neither did v2.0; the game only uses some of the pack's materials (the Dust Storm particles, for one). Already listed as "the pack's demo prefabs, not in the build" in Revision-Stranded-2026-12-17 and Changelog-2026-12-18e.
Assets/Scripts/Editor/SharedToolsProject.cs (this game's own part of the shared tools) adds the two prefab paths to SkipList, next to TextMesh Pro, BOXOPHOBIC and Not Used. Only these two files: the rest of the pack is still checked. Editor only, nothing in the build changes.
```

### If something fails
- To see their warnings again: remove the two "/_LightBeams/Prefabs/..." lines from SkipList in SharedToolsProject.cs.
- Compiles when Unity is focused again (Play was stopped). **Not run yet**: the next Play should show none of those lines.
