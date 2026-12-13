# HotkeyRow.cs comments
Source: src/ModManager/Ui/HotkeyRow.cs

## L18 `if (conflicts.Count > 0) ui.Text(text, $"Same key as: ...", "small warn");`
Amber (`warn`) so a clash stands out. The game's `bad` class leaves this text uncoloured in manager rows (seen in game 2026-12-07).
