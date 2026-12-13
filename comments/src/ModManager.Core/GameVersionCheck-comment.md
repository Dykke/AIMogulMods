# GameVersionCheck.cs comments
Source: src/ModManager.Core/GameVersionCheck.cs

## L8 `public static readonly IReadOnlyList<string> Tested = new[] { "1.0.11" };`
The game versions this manager and our mods were checked with, as `Application.version` gives them. A release checked with a new game version adds it here before it is packed.

## L10 `public static GameVersionWarning? For(string? gameVersion)`
Warn only, decided 2026-12-12: nothing is switched off, since turning mods off after every patch would interrupt everyone, even after a harmless one. An unreadable version gives no warning, as a warning on every start would teach players to ignore it.
