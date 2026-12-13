using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class ModRegistryTests
{
    private static readonly SettingSpec Cap = SettingSpec.Number("cap", "Cap", 0, 100, 1, 50);
    private static readonly SettingSpec Restart = SettingSpec.Toggle("deep", "Deep", false, requiresRestart: true);
    private static readonly SettingSpec Go = SettingSpec.Button("go", "Go");

    private static (ModRegistry Registry, SettingsStore Settings, LogBuffer Log) Make(TempDir dir)
    {
        var settings = new SettingsStore(dir.Path);
        settings.Load();
        var hotkeys = new HotkeyMap(dir.Path);
        hotkeys.Load();
        var log = new LogBuffer();
        return (new ModRegistry(settings, hotkeys, log), settings, log);
    }

    [Fact]
    public void Register_applies_defaults_and_enables()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        var mod = new FakeMod("a", Cap, Go);
        registry.Register(mod);
        Assert.Equal(new[] { ("cap", (object)50.0) }, mod.Applied);
        Assert.True(mod.IsEnabled);
        Assert.True(registry.IsRunning("a"));
    }

    [Fact]
    public void Register_refuses_a_reserved_id_from_another_assembly()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("alerts", Cap) { AssemblyName = "SomeoneElse.Mod" });
        Assert.Empty(registry.Mods);
    }

    [Fact]
    public void Register_does_not_enable_a_refused_mod()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        var mod = new FakeMod("alerts", Cap) { AssemblyName = "SomeoneElse.Mod" };
        registry.Register(mod);
        Assert.False(mod.IsEnabled);
    }

    [Fact]
    public void Register_logs_a_refused_mod_as_a_warning()
    {
        using var dir = new TempDir();
        var (registry, _, log) = Make(dir);
        registry.Register(new FakeMod("alerts", Cap) { AssemblyName = "SomeoneElse.Mod" });
        Assert.Equal(LogLevel.Warn, log.Lines.Single().Level);
    }

    [Fact]
    public void Register_names_the_reserved_id_when_it_refuses()
    {
        using var dir = new TempDir();
        var (registry, _, log) = Make(dir);
        registry.Register(new FakeMod("alerts", Cap) { AssemblyName = "SomeoneElse.Mod" });
        Assert.Contains("alerts", log.Lines.Single().Text);
    }

    [Fact]
    public void Register_names_the_assembly_when_it_refuses()
    {
        using var dir = new TempDir();
        var (registry, _, log) = Make(dir);
        registry.Register(new FakeMod("alerts", Cap) { AssemblyName = "SomeoneElse.Mod" });
        Assert.Contains("SomeoneElse.Mod", log.Lines.Single().Text);
    }

    [Fact]
    public void Register_lets_the_real_owner_take_the_reserved_id_after_a_refusal()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("alerts", Cap) { AssemblyName = "SomeoneElse.Mod" });
        registry.Register(new FakeMod("alerts", Cap) { AssemblyName = "AIMogulMods.Alerts" });
        Assert.Single(registry.Mods);
    }

    [Fact]
    public void Register_applies_saved_values()
    {
        using var dir = new TempDir();
        var (registry, settings, _) = Make(dir);
        settings.Set("a", "cap", 80.0);
        var mod = new FakeMod("a", Cap);
        registry.Register(mod);
        Assert.Equal(80.0, mod.Applied.Single().Value);
    }

    [Fact]
    public void Register_keeps_switched_off_mod_off()
    {
        using var dir = new TempDir();
        var (registry, settings, _) = Make(dir);
        settings.SetModEnabled("a", false);
        var mod = new FakeMod("a", Cap);
        registry.Register(mod);
        Assert.False(mod.IsEnabled);
        Assert.False(registry.IsAnyEnabled);
    }

    [Fact]
    public void Change_normalises_saves_and_applies()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        var mod = new FakeMod("a", Cap);
        registry.Register(mod);
        var applied = registry.Change("a", "cap", 250.0);
        Assert.Equal(100.0, applied);
        Assert.Equal(("cap", (object)100.0), mod.Applied.Last());
        var reloaded = new SettingsStore(dir.Path);
        reloaded.Load();
        Assert.Equal(100.0, reloaded.Get("a", Cap));
    }

    [Fact]
    public void Change_of_restart_setting_saves_without_applying()
    {
        using var dir = new TempDir();
        var (registry, settings, _) = Make(dir);
        var mod = new FakeMod("a", Restart);
        registry.Register(mod);
        var before = mod.Applied.Count;
        registry.Change("a", "deep", true);
        Assert.Equal(before, mod.Applied.Count);
        Assert.Equal(true, settings.Get("a", Restart));
        Assert.True(registry.NeedsRestart);
    }

    [Fact]
    public void Throwing_ApplySetting_fails_only_that_mod()
    {
        using var dir = new TempDir();
        var (registry, _, log) = Make(dir);
        var bad = new FakeMod("bad", Cap);
        var good = new FakeMod("good", Cap);
        registry.Register(bad);
        registry.Register(good);
        bad.ThrowOn = "apply";
        registry.Change("bad", "cap", 10.0);
        registry.Change("good", "cap", 20.0);
        Assert.True(registry.IsFailed("bad"));
        Assert.False(registry.IsRunning("bad"));
        Assert.Equal(20.0, good.Applied.Last().Value);
        Assert.Single(log.Lines, l => l.Level == LogLevel.Error);
    }

    [Fact]
    public void Failure_logged_once()
    {
        using var dir = new TempDir();
        var (registry, _, log) = Make(dir);
        var bad = new FakeMod("bad", Cap);
        registry.Register(bad);
        bad.ThrowOn = "apply";
        registry.Change("bad", "cap", 10.0);
        registry.Change("bad", "cap", 11.0);
        Assert.Single(log.Lines, l => l.Level == LogLevel.Error);
    }

    [Fact]
    public void Throwing_enable_fails_mod_at_register()
    {
        using var dir = new TempDir();
        var (registry, _, log) = Make(dir);
        var bad = new FakeMod("bad", Cap) { ThrowOn = "enable" };
        registry.Register(bad);
        Assert.True(registry.IsFailed("bad"));
        Assert.Contains("bad: enable failed: enable broke", log.Lines.Single().Text);
    }

    [Fact]
    public void DisableAll_turns_every_mod_off_and_back()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        var a = new FakeMod("a", Cap);
        var b = new FakeMod("b", Cap);
        registry.Register(a);
        registry.Register(b);
        registry.SetDisableAll(true);
        Assert.False(a.IsEnabled || b.IsEnabled);
        Assert.False(registry.IsAnyEnabled);
        registry.SetDisableAll(false);
        Assert.True(a.IsEnabled && b.IsEnabled);
    }

    [Fact]
    public void SetEnabled_saves_switch()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));
        registry.SetEnabled("a", false);
        var reloaded = new SettingsStore(dir.Path);
        reloaded.Load();
        Assert.False(reloaded.IsModEnabled("a"));
    }

    [Fact]
    public void SafeMode_disables_without_saving()
    {
        using var dir = new TempDir();
        var (registry, settings, _) = Make(dir);
        registry.EnterSafeMode();
        var mod = new FakeMod("a", Cap);
        registry.Register(mod);
        Assert.False(mod.IsEnabled);
        Assert.True(settings.IsModEnabled("a"));
        Assert.True(registry.IsSafeMode);
    }

    [Fact]
    public void Press_and_hotkey_reach_running_mod()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        var mod = new FakeMod("a", Go);
        registry.Register(mod);
        registry.Press("a", "go");
        registry.Hotkey("a.go");
        Assert.Equal(new[] { "go" }, mod.Pressed);
        Assert.Equal(new[] { "go" }, mod.Hotkeys);
    }

    [Fact]
    public void Hotkey_ignored_when_mod_off()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        var mod = new FakeMod("a", Go);
        registry.Register(mod);
        registry.SetEnabled("a", false);
        registry.Hotkey("a.go");
        Assert.Empty(mod.Hotkeys);
    }

    private static System.Collections.Generic.Dictionary<string, System.Collections.Generic.IReadOnlyDictionary<string, object>> Profile(string modId, string key, object value) =>
        new() { [modId] = new System.Collections.Generic.Dictionary<string, object> { [key] = value } };

    [Fact]
    public void ApplyProfile_applies_profile_value_to_mod()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        var mod = new FakeMod("a", Cap);
        registry.Register(mod);
        registry.ApplyProfile(Profile("a", "cap", 70.0));
        Assert.Equal(("cap", (object)70.0), mod.Applied.Last());
    }

    [Fact]
    public void ApplyProfile_applies_default_for_setting_missing_from_profile()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        var mod = new FakeMod("a", Cap);
        registry.Register(mod);
        registry.Change("a", "cap", 90.0);
        registry.ApplyProfile(Profile("b", "other", 1.0));
        Assert.Equal(("cap", (object)50.0), mod.Applied.Last());
    }

    [Fact]
    public void ApplyProfile_saves_values()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));
        registry.ApplyProfile(Profile("a", "cap", 70.0));
        var reloaded = new SettingsStore(dir.Path);
        reloaded.Load();
        Assert.Equal(70.0, reloaded.Get("a", Cap));
    }

    [Fact]
    public void ApplyProfile_clamps_out_of_range_value()
    {
        using var dir = new TempDir();
        var (registry, settings, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));
        registry.ApplyProfile(Profile("a", "cap", 500.0));
        Assert.Equal(100.0, settings.Get("a", Cap));
    }

    [Fact]
    public void ApplyProfile_flags_restart_when_restart_setting_changes()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Restart));
        registry.ApplyProfile(Profile("a", "deep", true));
        Assert.True(registry.NeedsRestart);
    }

    [Fact]
    public void ApplyProfile_leaves_restart_flag_when_restart_setting_unchanged()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Restart));
        registry.ApplyProfile(Profile("a", "deep", false));
        Assert.False(registry.NeedsRestart);
    }

    [Fact]
    public void ProfileSnapshot_includes_hotkeys()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));
        Assert.Equal("F7", registry.ProfileSnapshot()[ProfileStore.HotkeysSection]["a.go"]);
    }

    [Fact]
    public void ApplyProfile_binds_profile_hotkeys()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));
        registry.ApplyProfile(Profile(ProfileStore.HotkeysSection, "a.go", "F8"));
        var reloaded = new HotkeyMap(dir.Path);
        reloaded.Load();
        Assert.Equal("F8", reloaded.KeyFor("a.go"));
    }

    [Fact]
    public void ApplyProfile_keeps_hotkeys_out_of_settings()
    {
        using var dir = new TempDir();
        var (registry, settings, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));
        registry.ApplyProfile(Profile(ProfileStore.HotkeysSection, "a.go", "F8"));
        Assert.DoesNotContain(ProfileStore.HotkeysSection, settings.Snapshot().Keys);
    }

    [Fact]
    public void Running_labels_name_each_running_mod_with_its_version()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));

        Assert.Equal(new[] { "a 1.0" }, registry.RunningLabels());
    }

    [Fact]
    public void Running_labels_skip_a_mod_that_is_switched_off()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));
        registry.SetEnabled("a", false);

        Assert.Empty(registry.RunningLabels());
    }

    [Fact]
    public void Running_ids_list_each_running_mod()
    {
        using var dir = new TempDir();
        var (registry, _, _) = Make(dir);
        registry.Register(new FakeMod("a", Cap));
        registry.Register(new FakeMod("b", Cap));
        registry.SetEnabled("b", false);

        Assert.Equal(new[] { "a" }, registry.RunningIds());
    }
}
