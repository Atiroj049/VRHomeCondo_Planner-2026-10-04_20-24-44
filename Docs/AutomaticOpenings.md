# Automatic floor-plan doors and windows — 2026-11-03

## Behavior

Detect/Preview is now **AUTO-DETECT PLAN**. It detects walls, framed windows and door swing/leaf symbols. Green doors are automatically included by Generate Map. Orange doors remain review candidates. The manual window/door tools, hinge/swing controls and acceptance action are retained.

Detection is applied only when a new preview is requested. Existing generated rooms and saved JSON are not regenerated or migrated; old unconfirmed doors remain unconfirmed on restore. Furniture, scenes, packages and project settings were not changed. An existing APK requires rebuilding to include this code.

## Implementation

- `FloorPlanOpeningGaps` collects collinear wall gaps with geometric deduplication. It handles recessed exterior walls and avoids rejecting touching rectangle edges because of floating-point rounding.
- `FloorPlanWindows` looks for contrasting parallel frame strokes, rather than rejecting all windows shorter than 12% of the plan width. Pane brightness rejects uniform filled strips. Short mullion interruptions are allowed, and partial frame spans can be separated. Unmarked gaps are not classified by width alone.
- `FloorPlanDoors` matches both a quarter-circle swing and an open leaf. Small raster/jamb offsets are tolerated. Strong, unambiguous matches become confirmed automatically. A stricter search separates an entry door from adjacent glazed sidelights that share threshold strokes.
- `FloorPlanWindows.TrimAcceptedDoors` removes only accepted door spans from provisional glazing, retaining the remaining window. Detected windows and doors do not overlap.
- `FloorPlanImport` displays auto-ready/review counts and updated green/orange instructions.

## Evidence

Actual user source: `codex-clipboard-a09aef03-258c-475a-a0f7-86d91f0b639c.png`, 900 × 900 schematic plan. Read from the attachment; not installed as a new map or copied over user data.

At width 5.8 m, threshold .35, minimum wall length .35 m:

| Result | Before | After |
|---|---:|---:|
| Wall rectangles | 18 | 18 |
| Windows | 0 | 6 |
| Door candidates | 1 | 2 |
| Auto-ready doors | 0 | 2 |

The two doors are the bathroom entry and porch entry; the sixth window is the glazed span beside the porch entry. Six source window points and two source doorway points passed geometry assertions. Importer validation accepts the resulting plan. A temporary 3D construction fixture produced six framed/glass windows and two PlanDoor objects without manual acceptance, then was destroyed. Width 10 m also returned six windows and two auto-ready doors; use 5.8 m for the actual source scale.

`Home Sandbox > Validate Automatic Openings` runs portable synthetic checks: separate windows/doors, glazed entry, rotated and mirrored symbols, blank gaps, solid gray bands, and legacy unconfirmed-door JSON. `OpeningDetectionValidation.ValidateSchematicPlan(path)` checks this exact source image when available. Existing imported-door ownership validation also passed.

Unity Editor compilation and these regression checks passed. Some intermediate investigation runs failed and were fixed; their historical Console messages were not cleared. No target APK build or headset run was performed for this change.

## Limits

This remains rule-based orthogonal image analysis, not semantic AI. Frame strokes and door swing/leaf symbols must be visible. Ambiguous or missing symbols can still need review. Opening heights are the existing fixed window/door dimensions, not inferred from the drawing. Newly detecting an existing image can produce a different geometry-derived map key; existing layout files are not rewritten.
