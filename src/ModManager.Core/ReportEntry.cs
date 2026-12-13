namespace AIMogulMods.ModManager.Core;

internal sealed record ReportEntry(string Name, string? SourcePath, string Text)
{
    public static ReportEntry Of(string name, string text) => new(name, null, text);

    public static ReportEntry FromFile(string name, string path) => new(name, path, "");
}
