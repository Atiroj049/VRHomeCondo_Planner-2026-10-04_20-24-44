# Oversized door leaf — 2026-09-27

Read-only inspection of the user's persisted plan confirmed a 28.53 x 20.40 m plan with accepted door gaps of 2.697, 2.207 and 2.390 m. The builder made each entire gap a single leaf while retaining 2.1 m leaf height, explaining the giant slab.

Door frame span is now independent from the detected gap: legacy/default records use min(gap, 1.1 m). The rest of the original opening is filled with wall on the latch side, leaving the selected hinge and swing direction intact. A Door frame width slider adjusts each selected door from 0.7 to 1.6 m (limited by its gap); generated leaf width is frame span minus 0.11 m. The preview arc/line uses this same span. Explicit widths persist and are not enlarged by plan scaling. This is a single-door fit, not reconstruction of double-leaf or sliding doors. User save files were only read, not edited; default widths take effect when restoring the map after restarting Play.

Validation: runtime compilation passed. Production geometry tests cover all three actual gap lengths on both axes and hinge ends, default 1.1 m spans, manual 0.9 m spans and matching arc radii. Existing direction/window/spawn checks also pass. Live rendered appearance, interactions and collision behavior still require Unity verification. The overall 28.53 m plan scale was retained as requested; it is not a verified building dimension.
