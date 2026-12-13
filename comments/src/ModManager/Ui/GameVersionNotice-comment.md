# GameVersionNotice.cs comments
Source: src/ModManager/Ui/GameVersionNotice.cs

## L9 `private const float DelaySeconds = 2f;`
The pop-up is the game's own `Notify`, which goes away by itself, so it waits a moment after the UI appears. The Manage tab line and the text under the Mods entry stay.

## L24 `public static void Read()`
Called while the plugin loads, before the main menu is built, so the Mods entry can carry the warning. The version is the one the game itself reads for its error log.
