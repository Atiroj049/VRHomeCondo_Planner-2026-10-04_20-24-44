# Modern condo validation — 2026-09-07

Unity 6000.3.18f1 connected Editor, fresh Play Mode:

- Welcome opens before interior activation; ten initial furniture items are registered while interior is hidden.
- All ten initial furniture placements pass bounds and obstruction checks.
- Test chair placement inside a partition or kitchen cabinet is rejected; open corridor placement succeeds.
- Return to menu and resume retain the extra placed item; deletion restores the initial count.
- Capsule clearance checks pass both bedroom and both bathroom doorways (1.2 m openings).
- Console error query after the final test: zero entries.
- Visually inspected captured welcome UI and rendered overview at `Docs/Preview/modern-welcome.png` and `Docs/Preview/modern-plan.png`.

Not validated on physical Quest hardware; no APK build or persistence round-trip performed in this change. Furniture and fixtures use prototype primitive geometry. Open roof enables floor-plan inspection; windows are decorative opaque panels. Tests invoked runtime behavior via Editor MCP, not physical mouse/controller input.
