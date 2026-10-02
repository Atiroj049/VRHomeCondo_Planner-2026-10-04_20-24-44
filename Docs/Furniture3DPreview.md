# Desktop furniture preview cards

Apartment Assets now shows eight cards in a 4 x 2 grid with a rendered three-quarter view of each real prefab, name and category (or configured THB price). Clicking the card still spawns that catalog entry. Search and pagination remain available. These are static renders of the 3D models, not interactive orbit viewers. The headset's existing world list is unchanged.

FurniturePreview instantiates normalized library prefabs under an inactive off-room staging root, disables colliders/scripts and assigns a preview layer. A disabled monoscopic camera renders on demand into cached 324 x 240 textures, framing renderer bounds. The stage is active only during the explicit render call; clones are deactivated before deferred destruction. Textures are released on page/search changes, close and destruction. No user-room furniture or vendor prefabs are modified.

Validation: all runtime code compiles against installed Unity 6000.3.18f1 assemblies with ENABLE_INPUT_SYSTEM. Live Unity rendering is unavailable in this session; actual material appearance and performance remain unverified. Manual checks: open Assets, inspect tall/wide furniture, search, paginate repeatedly, close/reopen, click a card and place/cancel. Confirm the active room inventory contains only the user-spawned item and no preview objects.
