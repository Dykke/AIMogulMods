using AIMogulMods.ModManager.Core;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace AIMogulMods.ModManager;

public abstract class ManagedMod : BasePlugin, IManagedMod
{
    private Harmony? _patches;

    public abstract ModInfo Info { get; }

    public string AssemblyName => GetType().Assembly.GetName().Name ?? "";

    protected Harmony Patches => _patches ??= new Harmony(Info.Id);

    public override void Load() => Plugin.Instance.Registry.Register(this);

    public abstract void ApplySetting(string key, object value);

    public void SetEnabled(bool isEnabled)
    {
        if (isEnabled)
        {
            OnEnabled();
            return;
        }
        Patches.UnpatchSelf();
        OnDisabled();
    }

    public virtual void OnButton(string key) { }

    public virtual void OnHotkey(string id) { }

    protected abstract void OnEnabled();

    protected virtual void OnDisabled() { }
}
