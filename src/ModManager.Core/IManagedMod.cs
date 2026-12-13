namespace AIMogulMods.ModManager.Core;

public interface IManagedMod
{
    ModInfo Info { get; }

    string AssemblyName { get; }

    void ApplySetting(string key, object value);

    void SetEnabled(bool isEnabled);

    void OnButton(string key);

    void OnHotkey(string id);
}
