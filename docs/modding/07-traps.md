# 7. Traps of this game's build

The game is Unity with IL2CPP. A clean build proves nothing: try every new call in the game.

| Trap | What to do |
|---|---|
| The interop files list Unity's whole API, but the game removed many methods. Calling one throws "Method unstripping failed" or misbehaves | Test each Unity call in game. Known bad: the one argument `FindFirstObjectByType`, `ColorUtility.ToHtmlStringRGBA`, `GUIUtility.systemCopyBuffer`, `Input.GetKeyDown` |
| Legacy `Input` does not work | Declare a hotkey (page 2), or use UI Toolkit `KeyDownEvent` |
| The `TycoonUI` constructor cannot be patched | Test any new patch target in game before you build on it |
| A window removed by hand freezes the game | Close through `ModWindow` or `GameUi.CloseModal` |
| Writing to `ManagerHost.View.S` changes only a copy | Use `GameClock` or `GameActions` (page 4) |
| The game's `.column` class squeezes rows | Put rows in a plain `VisualElement` |
| A field is only as wide as its label | `ModFields.Share` |
| The `bad` text class does not colour | `warn` for amber, or `ModNote` |
| Passing a C# delegate straight to the game fails | `GameUi.Act`, or `DelegateSupport.ConvertDelegate` |
| Injected `MonoBehaviour` methods with parameters the interop cannot map (such as `System.Action`) | Mark them `[HideFromIl2Cpp]` |
| A game update renames a private method | Patch by name, check for null, log and carry on |

Get class and method names from your own reading of the game's interop files. Do not guess them.
