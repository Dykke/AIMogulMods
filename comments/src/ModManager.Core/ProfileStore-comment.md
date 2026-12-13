# ProfileStore.cs comments
Source: src/ModManager.Core/ProfileStore.cs

## L18 `public const string HotkeysSection = "_hotkeys";`
Sits beside the mod ids in a profile. The leading underscore keeps it apart from mod ids, the same way the configs tab uses `_manager` for its own sub-tab.

## L41 `public string FreeName(string name)`
Used by "Paste as new" so a pasted profile never overwrites one with the same name. Names compare without case so "fast run" and "Fast run" do not sit side by side. The stem is cut to keep the numbered name within `MaxNameLength`.

## L103 `var hotkeyIds = installed.SelectMany(m => m.Hotkeys.Select(h => $"{m.Id}.{h.Id}"))`
Pasted hotkeys are kept only for hotkeys that exist here: the manager's three and those of installed mods. Others are counted as skipped, like settings of mods that are not installed.

## L147 `if (value is string text && text.Length > MaxValueLength) return false;`
A key name is always text and short; a number, a switch or a long text under `_hotkeys` is damaged input and is skipped. The same length cap holds for every setting value, so a pasted profile cannot carry a large string into the settings file.

## L16 `public const int MaxImportEntries = 1000;`
A pasted profile is other people's text. The text is capped at 100000 characters already, and this caps the mods plus settings it may list, so a crafted profile cannot make the importer build a huge map. A real profile of ten mods with thirty settings each is far below it. Over the limit the whole paste is refused, not trimmed.

## L124 `if (value != null && IsAccepted(mod.Name, entry.Name, value, kinds, hotkeyIds)) map[entry.Name] = value;`
A value is kept only when the setting exists and its kind fits (number, switch or text). A value for a button, a list, an object, null or a number too big for a double is counted as skipped, never stored.
