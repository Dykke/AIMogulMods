using System;
using System.IO;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class UnmanagedPluginsTests
{
    private const string ManagerGuid = "zicarius.aimogulmods.modmanager";

    private static readonly LoadedPlugin Manager = new(ManagerGuid, "Mod Manager", "1.0.0", false);
    private static readonly LoadedPlugin Registered = new("zicarius.aimogulmods.alerts", "Alerts", "0.2.0", true);
    private static readonly LoadedPlugin Outside = new("someone.toolkit", "Toolkit", "2.1.0", false);
    private static readonly LoadedPlugin Refused = new("someone.fake", "Fake", "1.0.0", false);

    [Fact]
    public void Of_leaves_out_the_manager_itself()
    {
        Assert.DoesNotContain(Manager, UnmanagedPlugins.Of(new[] { Manager, Outside }, ManagerGuid));
    }

    [Fact]
    public void Of_leaves_out_registered_mods()
    {
        Assert.DoesNotContain(Registered, UnmanagedPlugins.Of(new[] { Registered, Outside }, ManagerGuid));
    }

    [Fact]
    public void Of_keeps_plugins_that_did_not_register()
    {
        Assert.Equal(new[] { Outside, Refused }, UnmanagedPlugins.Of(new[] { Manager, Registered, Outside, Refused }, ManagerGuid));
    }

    [Fact]
    public void Of_with_nothing_loaded_is_empty()
    {
        Assert.Empty(UnmanagedPlugins.Of(Array.Empty<LoadedPlugin>(), ManagerGuid));
    }

    [Fact]
    public void Label_is_the_guid_then_the_version()
    {
        Assert.Equal("someone.toolkit 2.1.0", UnmanagedPlugins.LabelOf(Outside));
    }

    [Fact]
    public void Id_replaces_spaces_so_the_label_splits_back_into_it()
    {
        Assert.Equal("my_plugin", UnmanagedPlugins.IdOf(new LoadedPlugin("my plugin", "My", "1.0.0", false)));
    }

    [Fact]
    public void Label_with_a_space_in_the_guid_keeps_the_id_in_front()
    {
        Assert.Equal("my_plugin 1.0.0", UnmanagedPlugins.LabelOf(new LoadedPlugin("my plugin", "My", "1.0.0", false)));
    }

    [Fact]
    public void Labels_and_ids_follow_the_plugin_order()
    {
        Assert.Equal(new[] { "someone.toolkit", "someone.fake" }, UnmanagedPlugins.IdsOf(new[] { Outside, Refused }));
    }

    [Fact]
    public void An_unmanaged_plugin_alone_tags_a_run_as_modded()
    {
        using var dir = new TempDir();
        var save = dir.File("20261204_154120_bc0063__manual_1.json");
        Assert.True(ModdedRuns.Write(save, UnmanagedPlugins.LabelsOf(new[] { Outside }), DateTime.UtcNow));
    }

    [Fact]
    public void The_tag_of_an_unmanaged_plugin_reads_back_as_its_id()
    {
        using var dir = new TempDir();
        var save = dir.File("20261204_154120_bc0063__manual_1.json");
        File.WriteAllText(save, "x");
        ModdedRuns.Write(save, UnmanagedPlugins.LabelsOf(new[] { Outside }), DateTime.UtcNow);
        Assert.Equal(new[] { "someone.toolkit" }, ModdedRuns.ModIdsOf(save));
    }
}
