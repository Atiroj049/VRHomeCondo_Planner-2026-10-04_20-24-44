# Import menu visibility — 2026-09-26

The user screenshot shows five map cards but no import entry point and a static 04 count. The importer previously drew its entry button in its own OnGUI at the default depth, before setting modal depth. StartScreen draws an opaque full-screen background at the same depth. Depending on callback order, that background can obscure the separate button. This mechanism is supported by source inspection; live reproduction is unavailable in this session.

The import entry now belongs to StartScreen and is drawn after its background, at (850,65,342,48) in the menu's 1280x720 coordinates. It opens FloorPlanImport through Open(); the importer renders only its modal. The map count uses Maps.Length. No scenes, geometry or saves are changed.

Static review confirms the button is within the menu bounds, above the title/cards, uses the menu's screen scaling, and restores GUI.matrix before returning after activation. MapCollection references the importer script. Unity MCP is unavailable in this session, so compilation and live click/render verification remain unverified.

Manual verification: run MapCollection at the user's window size and at 1920x1080; confirm IMPORT FLOOR PLAN at top right and count 05 with a restored imported map (04 without one). Open/close twice, browse an image, preview, then close and select/enter another map. The importer must not appear over gameplay or the VR menu.
