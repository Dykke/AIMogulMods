# ModManager.Core.csproj comments
Source: src/ModManager.Core/ModManager.Core.csproj

## L11 `<InternalsVisibleTo Include="AIMogulMods.ModManager" />`
Only what a mod author needs is public here: `IManagedMod`, `ModInfo`, `SettingSpec`, `SettingKind`, `HotkeySpec`, `ModNotice`, `NoticeQueue` and `ModManagerApi`. The rest (registry, stores, run tags, rules) is the manager's own and may change in any release, so it is internal. The manager plugin, the unit tests and the auto test harness see it through these lines.
