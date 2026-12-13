namespace AIMogulMods.ModManager.Core;

internal static class ModTableRules
{
    public static string[] Cells(int columnCount, string[] texts)
    {
        var cells = new string[columnCount];
        for (var i = 0; i < columnCount; i++) cells[i] = i < texts.Length ? texts[i] ?? "" : "";
        return cells;
    }
}
