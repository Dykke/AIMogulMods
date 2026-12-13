using AIMogulMods.ModManager.Core;
using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Kit;

public sealed class ModNote
{
    private const string WarnClass = "warn";

    public ModNote(TycoonUI ui, VisualElement parent, string text = "", ModNoteKind kind = ModNoteKind.Normal)
    {
        Label = ui.Text(parent, " ", "small");
        Set(text, kind);
    }

    public Label Label { get; }

    public void Set(string text, ModNoteKind kind = ModNoteKind.Normal)
    {
        Label.text = string.IsNullOrEmpty(text) ? " " : text;
        var token = ModNoteStyle.ColorTokenOf(kind);
        var hasToken = token != null && ManagerHost.Theme.Has(token);
        var styleClass = ModNoteStyle.ClassOf(kind);
        if (kind == ModNoteKind.Error && !hasToken) styleClass = WarnClass;
        Label.EnableInClassList("muted", styleClass == "muted");
        Label.EnableInClassList(WarnClass, styleClass == WarnClass);
        Label.style.color = hasToken ? new StyleColor(ManagerHost.Theme.Get(token!)) : new StyleColor(StyleKeyword.Null);
    }
}
