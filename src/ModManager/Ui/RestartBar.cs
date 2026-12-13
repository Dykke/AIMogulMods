using AITycoon.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

internal static class RestartBar
{
    public static void Add(TycoonUI ui, VisualElement parent)
    {
        if (!Plugin.Instance.Registry.NeedsRestart) return;
        ui.Text(parent, "Restart the game to apply the settings marked \"Needs a restart\".", "warn");
    }
}
