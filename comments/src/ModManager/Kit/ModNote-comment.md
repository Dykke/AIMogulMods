# ModNote.cs comments
Source: src/ModManager/Kit/ModNote.cs

## L13 `Label = ui.Text(parent, " ", "small");`
The label is made once and changed in place with `Set`, and an empty text is shown as a space, so a message appearing or going away never moves the controls around it.

## L19 `public void Set(string text, ModNoteKind kind = ModNoteKind.Normal)`
Normal is the game's `muted` text, a warning the game's `warn` class (amber). The game has no error colour and its `bad` class shows uncoloured in manager rows, so an error takes `--orange` from the theme tokens the manager reads, as the console does. When the tokens are not read yet, an error falls back to the amber `warn` class so it is still visible.
