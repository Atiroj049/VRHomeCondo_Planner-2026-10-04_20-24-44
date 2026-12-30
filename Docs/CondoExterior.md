# Condo exterior atmosphere

The room is presented as floor 6. Interior coordinates and furniture dimensions are unchanged; the city street is 15 m below the room floor. `StartScreen.Enter` creates one `CondoExterior` per map at runtime, alongside `RoomCeiling`.

`Resources/ExteriorCityLibrary.asset` references selected prefabs from Demo City By Versatile Studio. The full demo scene and vendor materials are untouched. Buildings, houses, street markings, sidewalks, and trees surround the condo. Decorative city colliders and prefab lights are disabled; city renderer shadows are disabled.

The requested night atmosphere is a compact nearby district: eight detailed prefab buildings in adjacent blocks, four small shops, and sixteen simple buildings along a single border. The distant skyline was removed following the user's headset performance constraint. Block centers are 34 m apart for the current maps; there is no city geometry at the former 100–140 m block centers. Trees and avenues fill the gaps. The ground spans 170 m for these maps.

Only four new street point lights are enabled, without shadows. Sixteen lamp pools share one mesh and an additive stereo-aware shader; border window lights share one low-complexity mesh. Readable scenery meshes are statically batched. Vendor meshes are not readable, so they are excluded from runtime static batching and share cached instancing-enabled material copies. Vendor imports are not changed to make meshes readable.

`CondoNightLighting` owns the runtime night sky, ambient colors, fog, reflection intensity and moon-colored directional light while the selected map is visible. It restores the prior lighting when the map is hidden. The existing four indoor lights receive a temporary intensity increase and pixel lighting for usable indoor brightness; their original settings are also restored. No additional interior lights are created.

The four built-in maps receive framed transparent windows and a front entrance. Window visuals retain the original full wall collider. The imported map keeps its accepted windows and doors; a front door is reused when found on the front boundary. Imported walls are never divided to insert a default entrance. If no accepted front door exists, the imported map still receives city scenery and night lighting, but no corridor is generated.

The corridor has a floor, ceiling, lights, room numbers, and neighboring entrances. Doors use the existing trigger/click interaction and obstacle checks. Walking bounds remain unchanged: the corridor and city are scenery to view, with no outdoor access enabled.

Corridor signs use the depth-tested VRDesktopSurface shader so they are occluded by closed doors. Runtime materials are disposed with the exterior root.

## Validation

- Unity commands compiled and executed successfully.
- All five current maps generated exactly one exterior, including repeated Ensure calls.
- Furniture counts remained 10 / 6 / 7 / 0 / 0; room HalfSize remained unchanged.
- Built-in entrance hinge reached 90 degrees; the imported front door reached 270 degrees (negative 90). Open corridor views were rendered and visually checked.
- City view through built-in and imported windows was rendered and visually checked. Preview images are under Docs/Preview/condo-*-qa.png.
- Movement checks retained the room boundary and solid windows.
- Diff whitespace checks passed for the implementation files.
- Final compact district checked across all five maps: one exterior/night owner each, unchanged furniture counts, four enabled street lights, no enabled decorative city colliders. Returning to the menu restored the original sky, sun intensity and ambient color after every map.
- The imported map's final city has 331 scenery renderers, with 237 in static batches. This is a geometry/render-state count, not a headset frame-rate result.
- Final night window, overview, and interior previews were rendered and visually checked: condo-dense-night-window-qa.png, condo-dense-night-overview-qa.png, condo-night-interior-qa.png.

These are Editor checks. Physical Quest visuals and frame rate, and a player build, have not been validated. The Editor also reports a pre-existing MetaXRFeature ErrorFormFactorUnavailable during XR initialization; successful camera renders do not establish headset connectivity.

## Imported entrance correction (2026-10-05)

The headset's Hampton plan contained no confirmed doors. The previous exterior fallback nevertheless cut the longest front wall and inserted one default door. An Editor reproduction using that wall's dimensions produced one added door and disabled the detected wall renderer/collider. This explains the built-in-style entrance appearing in the imported room without an accepted door.

Removed that fallback for imported maps. A corridor is created only when an existing accepted door lies on the front boundary; city scenery and night lighting remain available without one. Built-in entrance generation is unchanged.

`Home Sandbox > Validate Imported Door Ownership` runs three isolated regression fixtures: no accepted door, accepted front door, and accepted internal door. Each calls the entrance lookup twice and checks door counts, unchanged wall renderer/collider, and no newly generated exterior children. All three passed in Unity batch mode. Build logs are in `Builds/door-fix-build.log`. The interactive Editor encountered a native OpenXR crash before completing broader validation; headset visual verification is still required.

Android ARM64/IL2CPP APK build succeeded with zero errors and eight warnings: `Builds/HCO_V1-door-fix.apk`. Installation and physical-headset verification were deferred at the user's request. The installed `HCO_V1.apk` remains the older version until this update is installed.

Session furniture backups captured before Play-mode tests are under Docs/Preview/ExteriorSession. No saved layout files were overwritten by the exterior feature.
