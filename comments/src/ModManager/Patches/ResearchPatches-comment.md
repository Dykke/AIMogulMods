# ResearchPatches.cs comments
Source: src/ModManager/Patches/ResearchPatches.cs

## L17 `priority = Priority.Last`
Mods that add research in their own LoadData patch (GPU Fab, App Studio) go first, so an item can come after theirs.

## L20 `Patch(harmony, typeof(TechnologyGraph), "LayoutNodes", null, new HarmonyMethod(typeof(ResearchPatches), nameof(LayoutNodesPostfix)));`
The tree builds its nodes and sizes its names here, on every build and zoom.
