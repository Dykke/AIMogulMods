# ModSaveGame.cs comments
Source: src/ModManager.Core/ModSaveGame.cs

## L21 `if (isFirst && give != null) _bindings.Only(modId, _given, (_, added) => give(added));`
A mod that was off when the game started registers only when it is switched on. Without the open game's data it would write an empty file over that save's data. A mod that registers again is left alone: it has had every load and new game since, and reading the file again would undo what it changed since the last save.

## L40 `private void Give(string operation, Action<IModSaveBinding<TContext>> give)`
Switched off mods are given loads and new games too. Otherwise one switched back on holds another game's data and writes it into this game's file. Only writing is for running mods.
