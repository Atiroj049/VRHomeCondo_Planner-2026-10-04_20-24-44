# Hampton plan regression — 2026-09-21

Input: user-provided Hampton C1-02 marketing plan (2560 x 1806 JPEG).
Baseline reproduced at width 30 m, threshold .47, minimum 1.69 m: 18 rectangles and a 30 x 21.21094 m floor including page margins. Saved baseline: `Docs/Preview/hampton-before.json`.

Mechanisms: whole-page resampling to 256 pixels erased narrow strokes; physical scale included white space; destructive horizontal extraction removed pixels needed by vertical junctions; no stroke-thickness rejection distinguished fine drawing detail.

Fix: connected architectural-stroke auto-crop, up to 1024 crop pixels across, independent horizontal/vertical masks, minimum multi-pixel thickness, contained-rectangle deduplication. Default threshold .35 / minimum .35 m. Width now explicitly refers to the cropped plan. Saved plans retain compatibility; new sourceCrop metadata is optional for old stored geometry. Existing user layouts were not regenerated or overwritten.

Actual input result: crop UV `(0.236328, 0.207756, 0.527344, 0.534626)`; 28 wall rectangles. Provisional width 10 m yields depth 7.148438 m. Neither dimension is a verified building measurement. Output: `Docs/Preview/hampton-after.json`; visually inspected overlay: `Docs/Preview/hampton-corrected.png`.

Regression procedure (reference coordinates use the 1859 x 1312 user-message rendering):
- Wall points must fall in detected rectangles: (451,500), (779,500), (1082,650), (866,940), (1082,935), (920,1023), (650,844).
- Door points must remain outside rectangles: (720,735), (1018,735), (811,843), (1204,1025).
- Furniture points must remain outside rectangles: (580,530), (900,500), (1290,600), (1300,860).
- Convert reference point to normalized source UV (invert y), subtract sourceCrop origin, divide by crop size, then map to metric plan coordinates.
- Repeated detection must yield the same key. Existing synthetic PNG must remain valid with its centre door gap open.

All checks passed through Unity MCP; original-image overlay inspected. No semantic room recognition, dimensions inferred from furniture, window infill, curved/diagonal wall detection, irregular floor-footprint reconstruction or physical Quest validation is claimed. A final human check and known real-world width are still required.
