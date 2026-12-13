using System;
using AIMogulMods.ModManager.Ui;
using AITycoon.Runtime;
using HarmonyLib;
using UnityEngine.UIElements;

namespace AIMogulMods.ModManager.Patches;

internal static class MenuButtonPatches
{
    public const string StartMenuName = "main-mods";
    public const string TopMenuName = "top-mods";

    private const string Label = "Mods";
    private const string StartMenuSub = "Mods on and off, their settings and keys";
    private const string StartMenuNeighbour = "main-settings";
    private const string TopMenuNeighbour = "nav-tools";
    private const string TopMenuItemClass = "top-menu-item";
    private const string TopMenuLabelClass = "top-menu-label";
    private const string TopMenuIcon = "products";

    private static bool _hasLoggedStartFailure;
    private static bool _hasLoggedTopFailure;

    public static void Apply(Harmony harmony)
    {
        Patch(harmony, "BuildStartMenu", nameof(BuildStartMenuPostfix));
        Patch(harmony, "ToggleTopMenu", nameof(ToggleTopMenuPostfix));
    }

    private static void Patch(Harmony harmony, string method, string postfix)
    {
        var log = Plugin.Instance.Log;
        try
        {
            var original = AccessTools.Method(typeof(TycoonUI), method);
            if (original == null)
            {
                log.LogWarning($"Mods button: TycoonUI.{method} not found, open the manager with its keys");
                return;
            }
            harmony.Patch(original, postfix: new HarmonyMethod(typeof(MenuButtonPatches), postfix));
            log.LogInfo($"Mods button: patched TycoonUI.{method}");
        }
        catch (Exception e)
        {
            log.LogError($"Mods button: patching TycoonUI.{method} failed, open the manager with its keys: {e}");
        }
    }

    private static void BuildStartMenuPostfix(TycoonUI __instance)
    {
        try
        {
            var settings = Find(__instance.root, StartMenuNeighbour);
            var menu = settings?.parent;
            if (menu == null || Find(menu, StartMenuName) != null) return;
            var sub = GameVersionNotice.Current?.Short ?? StartMenuSub;
            var button = __instance.StartItem(menu, Label, sub, GameUi.Act(Open), false);
            button.name = StartMenuName;
            menu.Insert(menu.IndexOf(settings) + 1, button);
        }
        catch (Exception e)
        {
            if (_hasLoggedStartFailure) return;
            _hasLoggedStartFailure = true;
            Plugin.Instance.Log.LogError($"Mods button: adding it to the main menu failed, open the manager with its keys: {e}");
        }
    }

    private static void ToggleTopMenuPostfix(TycoonUI __instance)
    {
        try
        {
            var tools = Find(__instance.root, TopMenuNeighbour);
            var list = tools?.parent;
            if (tools == null || list == null || Find(list, TopMenuName) != null) return;
            var button = new Button(GameUi.Act(() =>
            {
                __instance.CloseTopMenu();
                Open();
            }));
            button.AddToClassList(TopMenuItemClass);
            button.name = TopMenuName;
            var tint = tools.childCount > 0 ? tools.ElementAt(0).TryCast<IconView>()?.Tint : null;
            button.Add(new IconView(TopMenuIcon, tint ?? UnityEngine.Color.white));
            TycoonUI.Plain(button, Label, TopMenuLabelClass);
            list.Insert(list.IndexOf(tools) + 1, button);
        }
        catch (Exception e)
        {
            if (_hasLoggedTopFailure) return;
            _hasLoggedTopFailure = true;
            Plugin.Instance.Log.LogError($"Mods button: adding it to the top menu failed, open the manager with its keys: {e}");
        }
    }

    private static void Open() => ManagerWindow.Toggle(ManagerWindow.ManageTabId);

    private static VisualElement? Find(VisualElement? element, string name)
    {
        if (element == null || element.name == name) return element;
        for (var i = 0; i < element.childCount; i++)
        {
            var found = Find(element.ElementAt(i), name);
            if (found != null) return found;
        }
        return null;
    }
}
