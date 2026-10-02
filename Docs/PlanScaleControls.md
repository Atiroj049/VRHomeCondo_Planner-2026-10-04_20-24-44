# User-controlled plan scale

The import panel now accepts an exact cropped-plan width in metres (Apply), with -10% and +10% buttons. It shows width, depth and rectangular footprint area (not net usable floor area). Both dimensions must remain within the existing 3–30 m limits.

Changing width proportionally rescales the current draft's wall and window rectangles, preserving manual window edits and updating its geometry key. Furniture and wall height are unchanged. Generate applies the draft as a new map geometry; existing imported maps containing furniture retain the previous replacement guard. This is a pre-generation control, not live scaling of a furnished map. Neither dimensions nor actual usable area are inferred from a marketing image.

Validation: runtime compilation passed against Unity 6000.3.18f1 with ENABLE_INPUT_SYSTEM. Source checked for input parsing, dimension bounds, proportional scaling of both feature lists and unchanged furniture scale. Live UI verification is pending. Check a detected plan with a manual window: set width 12.50, Apply, +10% (13.75), -10% (12.375); ensure footprint changes, window count stays constant and generation uses the new dimensions. Invalid and out-of-range inputs should show a message without changing the draft.
