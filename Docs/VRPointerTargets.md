# VR pointer targets

The controller beam ends at the closest surface instead of continuing through a blocked teleport target or using the full fallback length when a menu ray misses. Ray hits exclude the controller rig and every collider under the furniture being held. Furniture placement no longer extends the beam to a floor plane behind a closer object.

`VRPointerVisual` adds a 2.5 cm target dot for both hands. It uses a stereo-compatible unlit shader with depth testing and draws after the menu's transparent elements, so the dot remains visible over text and buttons. The marker has no enabled collider, hides when there is no hit, and follows the line's enabled state.

`VRDesktopSurface.Point` checks the actual depth of rendered UI elements. Backgrounds and text participate, including empty panel areas; the beam ends at the nearest rendered layer instead of the nominal screen plane behind it. Pointer coordinates and click handling use that same intersection.

Run `Home Sandbox > Validate VR Pointer Targets` for isolated checks of blocker distance, rig exclusion, marker visibility, empty-space rays, rendered UI background depth, menu clicking, and rays pointing away from the screen. `ImportedDoorValidation.BuildQuestPointerFix` runs these plus the imported-door regressions before building `Builds/HCO_V1-pointer-fix.apk`.

Physical Quest aiming, visual comfort, and stereo appearance still require a headset check. Installation is deferred at the user's request.

On 2026-10-05, all seven pointer checks and all three imported-door checks passed in Unity batch mode. The test caught an invalid Unity native object allocation in a component field initializer; the property block is now created during pointer configuration. Final build logs are in `Builds/pointer-fix-build-retry.log`.

The Android ARM64/IL2CPP build succeeded with zero errors and three warnings. `Builds/HCO_V1-pointer-fix.apk` includes both the pointer/UI correction and the imported entrance correction. It has not been installed on the headset.

## Free placement preview (2026-10-05)

Held furniture now moves and rotates through obstacles while the user searches for a position. Floor projection can drive the preview behind nearer obstacles, while the controller beam still stops at the nearest surface. Grid/contact snapping remains available at valid positions. Final placement still checks overlaps and room bounds; cancel restores the original pose.

Eight isolated checks passed in the connected Editor: wall-overlap preview, rejected overlap placement, movement across a wall, cancel restoration, accepted clear placement, preview beyond room bounds, rejected out-of-bounds placement, and restoration to the last placed position. Console error/exception query returned zero entries. These later changes are in the Unity project and are not included in the existing pointer-fix APK.

## Overlapping final placement (2026-10-05)

The user subsequently requested overlapping final placement for every furniture type, including bathtubs. `RoomSandbox.IsValid` now checks only room bounds and vertical limits, so wall/furniture overlap is accepted by placement and saved-layout restoration alike. No bathtub exception is configured. Player collision and controller beam clipping remain separate.

Seven connected-Editor checks passed: placement overlapping a wall, overlapping furniture, overlapping a bathtub, validation independent of placement order, room bounds, rejection outside room bounds, and cancel. The Console error/exception query returned zero entries. The existing APK predates this change.

## Latest Quest installation (2026-10-05)

`Builds/HCO_V1-latest.apk` was built from the saved MapCollection scene with the final overlap behavior and installed on Quest 2 with `adb install -r` (Success). Build result: zero errors, three warnings. Imported-door and pointer regressions ran before the build. Headset app files were backed up under `Builds/QuestBackup-20261005` before updating. The launcher start command was sent after installation; physical headset interaction and visuals still require user verification.
