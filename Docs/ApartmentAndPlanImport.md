# Apartment Kit and floor-plan image import

## Furniture sandbox

Open `MapCollection.unity`, enter a map, then press **Tab** or click **ASSETS**.
In Quest, press **X (left primary button)** or use the APARTMENT ASSETS world button.
The catalog has 56 Apartment Kit furniture prefabs, grouped by source folder, with desktop search and paging; VR has eight entries per page.
Select an entry, point at the floor and click/right-trigger to place. Select existing furniture to move it.
R/right-stick horizontal rotates; Q/E or right-stick vertical adjusts height; Delete/A removes; Esc/B cancels.
The base remains on the chosen height, allowing shelf/cabinet placement. This is ray placement with adjustable height, not a physics hand-grab simulation.
F5/SAVE and F9/LOAD preserve prefab identity and elevation. Imported furniture has no configured price, so it does not contribute to the sample THB total.
Original vendor assets are preserved. Normalized sandbox wrapper prefabs live in `Assets/HomeSandbox/ApartmentCatalog` with one bounding-box collider and original visuals. Demo scripts/animation/physics are removed from wrapper instances to avoid conflicting controls.
Assemblies taller than 2.8 m or wider/deeper than 8 m are uniformly reduced in the sandbox wrapper to fit the prototype room envelope; source prefab scale is unchanged.

## Import a PNG/JPG plan from the computer

1. In the map selector, click **IMPORT FLOOR PLAN (PNG / JPG)**.
2. Browse to the image, or paste its local path and click **Load path**.
3. The importer automatically crops to connected architectural strokes. Set the actual width of that cropped PLAN (3–30 metres), excluding page margins. The default 10 m is provisional, not an inferred dimension.
4. Click **DETECT / PREVIEW WALLS**. Adjust dark threshold and minimum wall length until red overlays match the intended walls and leave doors open.
5. Review cyan window suggestions. With **EDIT WINDOWS** enabled, click two endpoints in an empty opening to add a window, or right-click cyan to remove it. **Clear windows** removes all suggestions. Detect again resets these edits. Window sill/top defaults are 0.9/2.5 m.
6. Click **GENERATE MAP**. An additional Imported Plan card appears. Enter it, open ASSETS and furnish it. Windows generate sill walls, frames and transparent glass with obstacle colliders.

The detector is a bounded local pixel heuristic for horizontal/vertical dark runs. It does not use AI/OCR, infer dimensions, understand room labels, detect diagonal/curved walls or guarantee separation of furniture symbols from walls. Complex/scanned/coloured plans need preview adjustment. Doors are retained only when their gaps are visible in the source. Thin window/door drawing lines are not treated as solid walls. Wall height is 2.8 m. Images are limited to 10 MB / 4096 pixels per dimension; detection samples at most 1024 pixels across the auto-crop and caps output at 300 wall sections. Horizontal and vertical strokes are processed independently and thin details are filtered.

The latest generated geometry/image is stored locally in `Application.persistentDataPath/imported-plan-map.json` and `imported-plan.png`, and restored on startup. Furniture files use a geometry-derived `plan-xxxxxxxx-v1.json` key. This keeps different plan geometries from sharing a furniture save.
Replacing an imported plan with existing furniture is blocked; save and remove those pieces first. Only one imported-plan slot is offered at a time. Saving another geometry does not delete older furniture save files.

File import UI is currently desktop-only. Quest can use restored plan data, the map button and the furniture menu; there is no Android native file picker in this implementation. No cloud upload occurs.
