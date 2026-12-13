namespace AIMogulMods.ModManager.Core;

internal static class ModNoteStyle
{
    public static string ClassOf(ModNoteKind kind) => kind switch
    {
        ModNoteKind.Normal => "muted",
        ModNoteKind.Warning => "warn",
        _ => "",
    };

    public static string? ColorTokenOf(ModNoteKind kind) => kind == ModNoteKind.Error ? "--orange" : null;
}
