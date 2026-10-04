# Exit application

2026-10-04. Open the room menu (X in VR, MENU on desktop) and choose EXIT APP. A separate confirmation replaces the menu contents, offering SAVE CURRENT ROOM AND EXIT, EXIT WITHOUT SAVING, and CANCEL / KEEP DESIGNING. X/Escape can also close the room menu and clear confirmation.

Save and Exit saves only the currently selected room using LayoutStore.TrySave. Unsaved changes in other rooms are not saved; the confirmation states this explicitly. Holding furniture disables the save option. A save error leaves the application and confirmation open and displays the room status. Existing Save callers retain the void Save API. Confirming exit stops Unity Editor Play Mode under UNITY_EDITOR and calls Application.Quit in a player build.

Validation: Unity compiled; confirmation/cancellation, a guard against quitting without confirmation, held-item save rejection, and a deliberately missing-directory save failure passed in Play Mode. Exit Without Saving stopped Play. Save and Exit wrote a valid 10-item layout to an isolated QA path inside the workspace, then stopped Play. The temporary QA file was removed and user persistent saves were not overwritten. Diff whitespace check passed. Built-player shutdown and physical controller clicks remain untested.
