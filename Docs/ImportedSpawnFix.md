# Imported map spawn and outer boundary

The previous importer picked the first wall-free point scanning from the lower-left page rectangle. Such a point can lie outside the actual architecture. Movement previously checked only the rectangular page bounds and colliders.

Imported maps now build a convex outer safety boundary from detected wall corners and choose a spawn with at least 0.4 m wall/window clearance, preferring open space near the centre. Desktop movement and scripted XR teleport destinations require a 0.3 m inset within that boundary. Out-of-bound cached return positions fall back to the new spawn. Saved plan geometry and furniture files are unchanged; restoring a plan rebuilds its runtime boundary/spawn.

The boundary is a coarse convex envelope, not semantic reconstruction of a concave floor footprint. Wall colliders still govern internal walls/recesses. Physical headset movement is not constrained by this software check.

Validation: runtime compilation passed before the final simple return-position guard. A standalone harness using production geometry code and Hampton saved wall rectangles selected spawn (-0.05, 0.77578), confirmed its boundary inset and wall clearance, and rejected the outside margin. Existing window checks still passed. Live Editor locomotion, furnished spawn and device tests remain unverified. Restart Play and re-enter the restored imported map to apply the new spawn without regenerating or deleting furniture.
