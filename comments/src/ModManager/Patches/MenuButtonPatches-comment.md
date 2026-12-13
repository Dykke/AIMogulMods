# MenuButtonPatches.cs comments
Source: src/ModManager/Patches/MenuButtonPatches.cs

## L25 `public static void Apply(Harmony harmony)`
The manager's keys are numpad keys by default, which a laptop keyboard does not have, and rebinding happens inside the manager. A "Mods" entry in the game's own menus is the way in that needs no key. Both entries are only a way to open the window: they are not a setting and nothing can switch them off.

## L51 `private static void BuildStartMenuPostfix(TycoonUI __instance)`
The main menu is rebuilt on every `ShowStart`, so the entry is added after each build and skipped when it is already there. It sits after the game's Settings entry and uses the game's own `StartItem`.

## L70 `private static void ToggleTopMenuPostfix(TycoonUI __instance)`
In game v1.0.11 the top bar has one gear with a dropdown. The game builds the dropdown list every time it opens (`ToggleTopMenu`), and the same call closes it, so the postfix finds nothing to do on a close. The game's row builder is a local function that cannot be called, so the row copies its shape: a Button with the `top-menu-item` class, an icon and a `top-menu-label` text. The icon tint is copied from the Tools row. v1.0.4 had separate top bar buttons (`top-save`, `top-settings`), so the names here come from the v1.0.11 dump, not the older one.

## L84 `var tint = tools.childCount > 0 ? tools.ElementAt(0).TryCast<IconView>()?.Tint : null;`
Copying the neighbour's tint keeps the icon in the game's colour without reading a theme token.
