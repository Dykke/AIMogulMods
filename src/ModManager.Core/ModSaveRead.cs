namespace AIMogulMods.ModManager.Core;

public sealed record ModSaveRead<T>(T? Data, string? Problem, bool IsBlocked) where T : class;
