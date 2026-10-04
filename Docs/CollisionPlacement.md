# Wall collision and close placement

2026-10-02. Player locomotion previously checked only destination occupancy. Furniture could intersect walls during dragging, lifting and rotation; only the final placement was rejected. Placement also used a shrunken collision query and procedural bounds omitted protruding cabinet doors.

Changes:

- Desktop and joystick locomotion use the same capsule occupancy checks in steps of at most 4 cm, with sliding along blocked axes. Tracked horizontal head displacement is constrained against the last safe eye position while inside a room, including when a room panel is open. Teleport retains its line-of-sight and destination checks.
- Furniture translation and lifting sweep the full oriented collision box and stop about 2 mm before solids. Tangential dragging can continue along a wall. Rotation is checked at increments no greater than one degree and rejected if blocked.
- Near-surface snapping overrides the 25 cm placement grid within 12 cm, allowing close wall/furniture contact. With Grid off, contact snapping is disabled and free movement still stops at solid surfaces.
- Placement distinguishes touching from penetration using ComputePenetration with a 1 mm numerical tolerance. Procedural furniture collision bounds include all mesh geometry, including protruding doors; existing scene furniture receives the same bounds on Awake. Imported catalog models retain their adjusted model and collider scale.

Unity Play Mode validation passed twice, with the second run also checking furniture wall sliding:

1. Move the player 4 m across a temporary 2 cm wall: stopped at x=-0.28 m; diagonal movement slid along the wall.
2. Simulate 4 m horizontal tracked-head displacement: stopped before the same wall.
3. Drag a coffee table across the wall: stopped with 2.05 mm clearance; rotation into the wall was rejected; dragging along the wall and placing succeeded.
4. Drag a chair against another table: 3.05 mm clearance, valid placement.
5. Repeat wall contact with the 25 cm grid enabled: close placement remained possible.
6. Lift a table toward an overhead obstacle: stopped below it.
7. All original furniture placements in all five maps remained valid (counts 10/6/7/0/0). Temporary test geometry and furniture were removed. Runtime layouts were backed up in Docs/Preview/CollisionSession before recompilation; persistent saves were not overwritten.

Compilation and diff whitespace checks passed. Console still contains MetaXRFeature ErrorFormFactorUnavailable and MRUK shared-context initialization errors. Physical headset comfort and controller behavior have not been confirmed by these synthetic Play Mode checks.

Manual headset verification: walk toward a wall and diagonally along it; lean toward it with a room panel both open and closed; drag and rotate a cabinet beside the wall; place two cabinets side by side with Grid on and off. The body should stop/slide, panels should still close normally, and furniture should meet without visible overlap.
