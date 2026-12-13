# Directory.Build.targets comments
Source: Directory.Build.targets

## L3 `<Target Name="CheckGameInterop" BeforeTargets="ResolveAssemblyReferences" Condition="'$(UsesGameInterop)' == 'true'">`
A project that references the game's interop assemblies sets `UsesGameInterop` and gets one clear error here when the folder is missing, instead of dozens of "type not found" errors. The interop folder is made by BepInEx the first time the game starts with the loader installed, so that is what the message asks for. Core and test projects do not set it.
