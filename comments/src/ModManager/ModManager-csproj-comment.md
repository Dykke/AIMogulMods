# ModManager.csproj comments
Source: src/ModManager/ModManager.csproj

## L17 `<InternalsVisibleTo Include="AIMogulMods.AutoTest" />`
Only the auto test harness (a dev mod, never shipped) sees the manager's internals: it changes another mod's setting, reads a hotkey and listens for the manager hotkeys. Every other mod, ours and an outside modder's, builds on the public types only: `ManagedMod`, `ManagerHost.Root`, `View`, `App`, `Frame`, `GameUi`, `Plugin.Guid`, `Plugin.Instance.DataDir` and `Plugin.Instance.IsModRunning`. `examples/HelloMod` is the proof.
