using System;
using Il2CppInterop.Runtime;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Ui;

public static class GameUi
{
    public static Il2CppSystem.Action Act(Action action) => DelegateSupport.ConvertDelegate<Il2CppSystem.Action>(action)!;

    public static Il2CppSystem.Action<bool> Act(Action<bool> action) => DelegateSupport.ConvertDelegate<Il2CppSystem.Action<bool>>(action)!;

    public static VisualElement? FindUp(VisualElement element, string className)
    {
        for (var current = element; current != null; current = current.parent)
        {
            if (current.ClassListContains(className)) return current;
        }
        return null;
    }

    public static bool IsShown(VisualElement? element) => element != null && element.panel != null;

    public static void CloseModal(VisualElement? overlay)
    {
        if (!IsShown(overlay)) return;
        var ui = ManagerHost.View;
        if (ui != null) ui.CloseOverlay();
        else overlay!.RemoveFromHierarchy();
    }
}
