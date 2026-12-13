# UnmanagedPlugins.cs comments
Source: src/ModManager.Core/UnmanagedPlugins.cs

## L8 `public static IReadOnlyList<LoadedPlugin> Of(IEnumerable<LoadedPlugin> loaded, string managerGuid) =>`
A BepInEx plugin that did not register with the manager still changes the game, and the manager can neither switch it off nor see its settings. It counts as a mod for the modded run tag and for the achievement block, and it counts even when "Disable all mods" or safe mode is on, because those switches do not reach it. The manager itself and registered mods are left out. A mod whose registration was refused is not registered, so it shows up here.

## L11 `public static string IdOf(LoadedPlugin plugin) => plugin.Guid.Replace(' ', '_');`
A run's saved mod label is `id version` and is split at the first space, so a GUID with a space would be cut short. The space is replaced the same way when writing and when comparing.
