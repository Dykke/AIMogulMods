# 8. Living with other mods

## Patch only what you must

If the manager offers it (save data, days and months, research, menus), use the manager, not your own patch. One patch for everyone is one thing that can break.

## Game methods already patched

By the Mod Manager:

| Method | Why |
|---|---|
| `SaveStore.Save`, `Prepare`, `Load` | Mod save data, save backups, the modded run tag |
| `SaveSlots.List`, `Delete` | The tag in the load list, removing mod files |
| `GameBootstrap.BeginSession`, `LoadData` | New sessions, mod research |
| `Simulation.NewGame` | Fresh mod data in a new game |
| `Simulation.DailyHardware`, `MonthlyVendors` | `GameClock` and queued actions |
| `Simulation.AiIgnores`, `AutoPickResearch` | Keeping rivals and auto research off mod research |
| `TechnologyGraph.LayoutNodes` | Research headings |
| `TycoonUI.BuildStartMenu`, `ToggleTopMenu` | The Mods menu entry |
| `SteamService.Unlock`, `Mark`, `Sync`, `Add` | The optional achievement block |

By GPU Fab: `GameBootstrap.LoadData`, `Simulation.DailyHardware`, `MonthlyVendors`, `VendorPayout`, `BuyServers`, `Checkout`, `AiIgnores`, `AutoPickResearch`, `SaveStore.Save`, `Prepare`, `Load`, `SaveSlots.Delete`, `TycoonUI.CityTraits`.

By Alerts: `SaveStore.Load`.

## Who patches what, in the game

The **Shared game code** part of the Manage tab lists every game method that more than one mod patches, with the names of the mods. Under it, one line lists what the Mod Manager patches on behalf of every mod. When the tab is built, the same list goes to the log as a `Patch list:` line, once each time it changes.

Two mods on one method is often fine, so the list is not a warning. When a player sees two mods clash, it shows where to look first.

To be shown by name, give your Harmony instance your plugin GUID as its id, or the GUID followed by a dot and anything else (`yourname.mymod.research`). A mod registered with the manager is shown with the name in its `ModInfo`. Any other id is shown as it is.

The list sees only Harmony patches. A mod that changes the game another way, such as a native hook, is not in it. If the list cannot be read, the tab says so and the console says why.

## Sharing a method

- Prefer a postfix. A prefix that returns false stops the game's method and every patch that expected it to run.
- Catch your own exceptions inside a patch. A mod must never crash the game.
- Do not mix a native hook (MinHook and the like) and Harmony on one method. That is the known way two mods break each other.

## Names that must not clash

Start your mod id, research ids, ledger categories, notice kinds and save suffix with your own name. Name your DLL after yourself too: the `AIMogulMods.` prefix is for ours.
