# 1. Getting started

## Install the loader and the manager

1. Close the game.
2. Find the game folder: in Steam, right click AI Mogul, Manage, Browse local files.
3. Unzip `AIMogulLoader-<version>.zip` into that folder, then `AIMogulModManager-<version>.zip`.
4. Start the game. The first start is slow: the loader writes the game's interop files into `BepInEx\interop`. You compile against those, so this step cannot be skipped.
5. On the main menu you should see a **Mods** entry. Close the game.

Use our loader. At the time of writing no public BepInEx build runs this game's Unity version.

If something is wrong, `BepInEx\LogOutput.log` in the game folder says why.

## Tell the build where the game is

Set an environment variable, then open a new terminal:

```powershell
setx AIMOGUL_GAME_DIR "C:\Program Files (x86)\Steam\steamapps\common\AI Mogul"
```

## Build the sample

From the repository folder:

```powershell
dotnet build examples\HelloMod -c Release
```

Copy `examples\HelloMod\bin\Release\net6.0\AIMogulMods.HelloMod.dll` into a new folder, `BepInEx\plugins\HelloMod`, inside the game folder. Start the game, load a game and press F9.

## Make your own mod

Create a folder with two files.

`MyMod.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <AssemblyName>YourName.MyMod</AssemblyName>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <GameDir>$(AIMOGUL_GAME_DIR)</GameDir>
    <BepInExCore>$(GameDir)\BepInEx\core</BepInExCore>
  </PropertyGroup>

  <ItemGroup>
    <Reference Include="$(BepInExCore)\BepInEx.Core.dll" Private="false" />
    <Reference Include="$(BepInExCore)\BepInEx.Unity.IL2CPP.dll" Private="false" />
    <Reference Include="$(BepInExCore)\0Harmony.dll" Private="false" />
    <Reference Include="$(BepInExCore)\Il2CppInterop.Runtime.dll" Private="false" />
    <Reference Include="$(BepInExCore)\Il2CppInterop.Common.dll" Private="false" />
    <Reference Include="$(GameDir)\BepInEx\interop\*.dll" Private="false" />
    <Reference Include="$(GameDir)\BepInEx\plugins\AIMogulMods\AIMogulMods.ModManager.dll" Private="false" />
    <Reference Include="$(GameDir)\BepInEx\plugins\AIMogulMods\AIMogulMods.ModManager.Core.dll" Private="false" />
  </ItemGroup>

</Project>
```

`MyModPlugin.cs`:

```csharp
using AIMogulMods.ModManager;
using AIMogulMods.ModManager.Core;
using BepInEx;

namespace YourName.MyMod;

[BepInPlugin(Guid, "My Mod", "1.0.0")]
[BepInDependency(Plugin.Guid)]
public sealed class MyModPlugin : ManagedMod
{
    public const string Guid = "yourname.aimogul.mymod";

    public override ModInfo Info { get; } = new(
        "yourname_mymod",
        "My Mod",
        "1.0.0",
        "YourName",
        new SettingSpec[0],
        new HotkeySpec[0]);

    public override void ApplySetting(string key, object value)
    {
    }

    protected override void OnEnabled() => Log.LogInfo("My Mod is on");
}
```

`dotnet build -c Release`, copy your DLL into `BepInEx\plugins\MyMod` and start the game. Open Mods: your mod is in the list with its on and off switch.

Pick the mod id once (`yourname_mymod` here) and never change it. Settings, hotkeys, save files and research are kept under it.
