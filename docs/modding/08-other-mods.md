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

## Sharing a method

- Prefer a postfix. A prefix that returns false stops the game's method and every patch that expected it to run.
- Catch your own exceptions inside a patch. A mod must never crash the game.
- Do not mix a native hook (MinHook and the like) and Harmony on one method. That is the known way two mods break each other.

## Names that must not clash

Start your mod id, research ids, ledger categories, notice kinds and save suffix with your own name. Name your DLL after yourself too: the `AIMogulMods.` prefix is for ours.
