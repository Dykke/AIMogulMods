namespace AIMogulMods.ModManager.Core;

internal sealed record LoadedPlugin(string Guid, string Name, string Version, bool IsRegistered);
