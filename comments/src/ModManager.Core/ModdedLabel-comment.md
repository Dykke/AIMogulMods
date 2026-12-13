# ModdedLabel.cs comments
Source: src/ModManager.Core/ModdedLabel.cs

## L14 `public static string? Apply(string? name, IReadOnlyList<string>? modNames = null)`
The label names at most two mods and counts the rest (`[Modded: GPU Fab, Cheats, +2]`), so a run with many mods does not push the company name out of the list row. An older label is stripped before the new one goes on, so a cached summary never carries two labels or a stale mod list. The game stores a company as `<local name>|<English name>` in the save summary and shows one side by language, so both sides get the label. It goes in front, not behind, so a long name that the load list shortens still shows it. Applying it twice changes nothing, because the game keeps its summaries in a cache and the list is built many times.
