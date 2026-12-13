# ManagerHost.cs comments
Source: src/ModManager/ManagerHost.cs

## L63-L70 `private static void ListenForKeys(VisualElement root)`
Hotkeys come from UI Toolkit `KeyDownEvent` on the panel's top element, trickling down so the manager sees a key before game elements do. Legacy `Input.GetKeyDown` is stripped from this game and its rebuilt copy reads one keypad press as all three manager keys. See `docs/modding/07-traps.md`.

## L72-L100 `private static void OnKeyDown(KeyDownEvent key)`
Each press also sends a character event with `keyCode` None, and a held key repeats, so both are dropped. While a hotkey row waits for a key (lines 79 to 86) the next key goes to it and stops there, so it does not also fire a hotkey. The handler runs inside a UI event, so a failure is caught here and logged once instead of reaching the game.

## L137-L144 `private static void TickRoot()`
A Harmony postfix on the `TycoonUI` constructor does not work on this build: Il2CppInterop logs "Failed to init IL2CPP patch backend" for it and the native call never reaches the patch. So the root is looked up through `GameBootstrap.View.root` once a second, and a new root (a save loaded, back to the menu) is attached when its pointer changes. It uses the two-argument `FindFirstObjectByType` because the game build stripped the one-argument overload. See `docs/modding/07-traps.md`.

## L147-L157 `private static void TickTheme()`
Styles resolve a frame or more after `TycoonUI` builds its root, so the tokens are read once a second, up to 30 times, rather than once at attach.

## L159-L175 `private static void Route(string hotkeyId, string keyName)`
The manager's own keys (Numpad `/`, `0`, `*`) work everywhere, because the main menu is where you switch mods on and off before loading a run. A mod's keys only work while a game is running (`TycoonUI.InGame`): a mod's windows and actions read the running simulation, and before this the GPU fab window opened on the main menu with nothing behind it (the user's report, 2026-12-08). The block is logged once per launch so a key that seems dead is explained in the log.

## L177-L184 `private static bool IsTyping(VisualElement? target)`
The event target can be the inner text input of a field, not the field, so the check walks up to any `unity-base-text-field`. This keeps Numpad `/` typed into a game search box from opening the manager.
