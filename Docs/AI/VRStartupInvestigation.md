# VR startup investigation — 2026-10-02

Reported symptom: after connecting VR and pressing Play, the project view appears empty. Whether the empty view is in the headset, Unity Game tab, or both is awaiting user clarification.

Baseline: active project D:/VRHomeCondo_Planner; Unity 6000.3.18f1; OpenXR 1.18.0; StandaloneWindows64; scene Assets/HomeSandbox/Scenes/MapCollection.unity. Startup menu and camera present, interior intentionally inactive until Enter. Existing user modifications preserved.

Diagnostic Play Mode result: XRSettings.isDeviceActive=False; XRSettings.enabled=False; no active XR loader, no display subsystem, no input devices. Welcome menu active at (0,1.6,-6), camera at (0,1.65,-8), menu center viewport (0.50,0.48,2), so menu is in front of the desktop camera.

Editor.log for this attempt: xrGetSystem: XR_ERROR_FORM_FACTOR_UNAVAILABLE. Windows OpenXR ActiveRuntime points to D:/Meta Horizon/Support/oculus-runtime/oculus_openxr_64.json. OVRServer_x64 and OVRRedir running. This confirms that this Play attempt could not obtain a headset from the Meta OpenXR runtime. It does not establish the precise cause of the user's earlier blank view.

Hypotheses: missing scene/camera contradicted by live scene inspection; disabled XR startup contradicted by InitManagerOnStart=True and initialization log; unavailable headset connection supported by the native xrGetSystem error; headset pose/menu orientation untested because no XR devices were available.

No runtime scripts, scene files, packages or XR settings changed. Diagnostic Play Mode stopped. No confirmed project fix applied.

Next reproduction: establish Quest Link/Air Link session inside headset before entering Play Mode, confirm PC headset connection, then inspect running OpenXR display and tracked head/controllers. If XR starts but the menu remains invisible, compare head pose and camera/menu viewport before editing placement.

## Connected headset follow-up

With the user in Play Mode, OpenXR display and input were running with Floor origin. Head tracking was valid at local (0.68,1.12,-0.50), yaw 185.37 degrees. Welcome menu center viewport z was -2.15, proving that the menu was behind the tracked view. No Console errors.

A targeted live rig yaw/position correction moved menu center to viewport (0.50,0.43,2.02), directly validating the heading/offset cause.

Persistent fix: SandboxInput.SetViewPose compensates tracked head yaw and horizontal position when spawning, waits for a valid head pose when needed, and keeps normal head movement after alignment. StartScreen uses eye-centered spawn poses for welcome, entry and resume, and records the eye floor position / world heading when returning to menu.

Scripts compiled successfully, changed-file diff whitespace check passed. An attempted reflection-based synthetic probe was rejected by the Unity command namespace policy before execution; no synthetic test pass is claimed. After restarting Play Mode, the headset was temporarily unavailable, so the final physical-headset startup and controller checks remain pending. The earlier live correction was verified with the real headset pose. Play Mode was left running for user verification.

Post-fix public runtime checks passed in desktop fallback: welcome center viewport (0.50,0.48,2); first room entry matches the selected map spawn; return-to-menu and resume preserve eye horizontal position and heading. No layout files were saved. Headset display was not running during these checks; these are not physical VR passes.

## Stereo rendering diagnosis after driver rollback

Driver verified as 591.86 on RTX 5050 Laptop. Connected Quest 2, Direct3D12, Built-in Forward, OpenXR SinglePassInstanced. Camera capture rendered the welcome menu, but a frame-end ScreenCapture screenshot and the user headset view were only the clear/background color. Menu renderers were active, supported and in front of both stereo view matrices.

Discriminating experiments: disabling camera occlusion culling did not restore the Game frame; restored to True. Disabling automatic XR camera tracking did not restore the Game frame; restored automatic tracking. No diagnostic camera/scene mutations retained.

Changed only Windows Standalone OpenXR renderMode from SinglePassInstanced to MultiPass through the Editor API, saved settings, and restarted Play. OpenXR remained active. Frame-end screenshot vr-multipass.png now contains menu buttons/text and a controller pointer, compared with background-only vr-game-frame.png. This validates a Windows stereo rendering workaround for this configuration, not a specific engine/driver internals root cause. Android render mode remains unchanged. MultiPass has a potential GPU/CPU rendering cost; APK/device rendering and prolonged-session stability are not tested.

Evidence artifacts: Docs/Preview/vr-game-frame.png, vr-no-occlusion.png, vr-manual-tracking.png, vr-multipass.png. Leave Play running for user confirmation in the headset.

User confirmed that the headset now displays the menu and controller pointer after MultiPass change. Original blank-view reproduction is resolved for the current connected session. Console error query returned zero errors. Windows settings were reviewed: renderMode changed 1 -> 0; Unity also reordered the same feature references during loader initialization without enabling/disabling additional features.
