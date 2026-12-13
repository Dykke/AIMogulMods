# ModRegistry.cs comments
Source: src/ModManager.Core/ModRegistry.cs

## L35 `public IReadOnlyList<string> RunningIds() => _mods.Where(m => _running.Contains(m.Info.Id)).Select(m => m.Info.Id).ToList();`
Ids of the mods that are on and not failed. A run's saved mods are compared with this list by id, so a new version of a mod does not count as a different mod.

## L37 `public IReadOnlyList<string> RunningLabels() =>`
What the modded-run tag writes to a save: `id version` for each mod that is switched on and not failed. The Mod Manager itself is not a mod in this list, so a game with only the manager installed is a plain game.

## L122 `public IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> ProfileSnapshot()`
A profile is the whole setup: every mod setting plus every hotkey (the user's choice, 2026-12-07). Hotkeys ride in the reserved `_hotkeys` section so the profile file and the `AIMM1:` text stay format 1.

## L129 `public void ApplyProfile(IReadOnlyDictionary<string, IReadOnlyDictionary<string, object>> values)`
A profile replaces everything: a setting or hotkey missing from it goes back to its default, so an older profile without `_hotkeys` resets the keys. Each value is normalised (clamped, snapped) and written back before saving, so a hand-edited or pasted profile cannot store an out-of-range number. A restart-only setting raises the restart notice only when its value actually changes.

## L46 `public void Register(IManagedMod mod)`
A reserved id (`ReservedModIds`) from an assembly that is not ours is refused before anything else, so an outside mod that loads first cannot take the id of GPU Fab or Alerts and be handed their saved settings. The assembly name comes from the `ManagedMod` base class, not from the mod, so a mod cannot name itself. This is not proof of origin: any assembly can be called `AIMogulMods.Something`. That waits for DLL signing in a later manager version; `SECURITY.md` says what signing covers today.
