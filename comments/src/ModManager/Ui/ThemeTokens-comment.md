# ThemeTokens.cs comments
Source: src/ModManager/Ui/ThemeTokens.cs

## L42 `for (var element = root; element != null; element = element.parent)`
UI Toolkit only shows a custom property on the element whose rule declares it. Which element holds the game's `--` variables (its root, a parent, or the panel root) was not known when this was written, so the lookup walks up and `Report()` logs where each token was found. See `docs/modding/05-windows.md`.
