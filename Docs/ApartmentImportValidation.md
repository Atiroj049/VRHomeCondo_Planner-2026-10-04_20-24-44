# Validation — 2026-09-21

- Connected Unity 6000.3.18f1; active project root verified.
- Catalog contains 56 Apartment Kit source prefabs, each with a normalized wrapper collider. All inspected materials report supported shaders.
- Play Mode: all 56 wrappers spawn, pass empty-room placement checks, select, rotate, change elevation, cancel to their original transform, and delete.
- JSON roundtrip preserves stable prefab key, yaw and elevation; reconstructed prefab validates at that elevation.
- Catalog open, page change and close tested through the runtime API.
- Synthetic PNG fixture (`Docs/Preview/test-floorplan.png`) loads, detects six wall sections, preserves its central doorway, uses 10m width and becomes a selectable fifth map.
- Desktop catalog screenshot inspected. Tested runtime methods through MCP; physical keyboard/controller UI click paths have not been automated.
- Disk save/load roundtrip was not run. The initial attempt combining persistence and temporary-file cleanup was blocked by the tool; validation used JSON roundtrip and prefab reconstruction instead.
- Real user floor plans, Quest hardware, Android file picking and an APK build are not validated. Desktop-only file import and orthogonal-line detection limitations are documented in `ApartmentAndPlanImport.md`.
