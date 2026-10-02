# Desktop room menu — 2026-09-26

The top-right MENU button now opens an intermediate room menu rather than immediately navigating home. The menu exposes the ten original furniture items, Apartment Assets, save/load, grid, selected-item rotation/cancel/delete, resume and BACK TO HOME / CHOOSE MAP. Escape closes it. Apartment Assets and the room menu are mutually exclusive.

The shared world catalog is hidden for desktop and enabled for XR, where the existing ray-operated controls remain available. No scene rebuild or save changes are needed. Desktop movement and placement are suspended while either menu is open. Toolbar clicks and the frame after closing a panel are excluded from world picking, preventing menu actions from also placing/selecting furniture. The status HUD moves to the bottom to keep toolbar buttons clear.

Validation: runtime sources compile with Unity 6000.3.18f1 assemblies for both ENABLE_INPUT_SYSTEM and legacy-input branches. Source review covered menu/asset transitions, return-home handling and viewport scaling. Live Editor/UI and Quest tests are not available in this session.

Manual check: enter any map; verify no world catalog obstructs desktop view; click MENU to stay in the room with the intermediate panel. Resume/Escape, reopen, spawn a basic piece, reopen while holding it, rotate/cancel/delete. Switch to Apartment Assets and spawn. Save/load. Return home through the panel and enter another map. Check a small Game view and a full-screen view; check XR still exposes the world controls.
