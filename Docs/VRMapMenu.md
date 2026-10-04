# Desktop-style VR map selection

2026-10-02. VRMapMenu presents the Desktop map collection layout as world-space cards: shared preview textures, titles/descriptions, selected card highlight, and Enter/Resume action. Native controller rays use existing RoomButton commands 11 and 10. Imported plans rebuild the same cards rather than adding a separate legacy floating button. No new packages or scene wiring required; StartScreen creates the presentation at runtime.

The screen is placed once per menu opening at tracked eye height, 3.5m ahead, with horizontal orientation. It remains fixed while the user moves their head. Original welcome children are hidden during runtime; desktop IMGUI remains the desktop presentation. File browsing/import remains a Desktop capability; there is no native headset file picker in this change.

Validation: Unity compiled; selection commands passed for all five cards including imported plan; Enter selected map and return to menu passed; controller raycast paths checked; menu preview image visually reviewed at 1920x1080, with all cards and text visible. Temporary QA camera, layers and activation changes restored. Current furniture session backed up under Docs/Preview/VRMenuSession and restored without writing persistent layout saves. Physical headset confirmation is still required if XR was unavailable after the script restart. Prior Windows MultiPass rendering setting remains configured.

Files: Assets/HomeSandbox/Runtime/VRMapMenu.cs (+ generated .meta), StartScreen.cs, FloorPlanImport.cs. Visual evidence: Docs/Preview/vr-menu-cards-qa.png.
