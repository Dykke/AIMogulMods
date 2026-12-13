# ReservedModIds.cs comments
Source: src/ModManager.Core/ReservedModIds.cs

## L10 `private static readonly HashSet<string> Ids = new(StringComparer.OrdinalIgnoreCase)`
The ids our own mods use in their `ModInfo` (GPU Fab, Alerts, AI Rival, App Studio) plus `modmanager`, which no mod registers but must stay free of impostors. Compared without case so `GpuFab` does not slip past. A new mod of ours adds its id here in the same change.

## L19 `public static bool IsRefused(string modId, string assemblyName) =>`
Ours means an assembly name that starts with `AIMogulMods.`. The dot matters: `AIMogulModsEvil` is not ours. An empty assembly name is refused.
