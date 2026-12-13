using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class PatchOwnersTests
{
    private const string ManagerGuid = "zicarius.aimogulmods.modmanager";

    private static readonly Dictionary<string, string> Names = new()
    {
        [ManagerGuid] = "Mod Manager",
        ["gpufab"] = "GPU Fab",
        ["hello"] = "Hello Mod",
        ["hello.extra"] = "Hello Extra",
    };

    private static PatchedMethod Method(string name, params string[] owners) => new(name, owners);

    [Fact]
    public void NameOf_a_known_id_is_its_name()
    {
        Assert.Equal("GPU Fab", PatchOwners.NameOf("gpufab", Names));
    }

    [Fact]
    public void NameOf_a_sub_id_is_the_name_of_its_mod()
    {
        Assert.Equal("GPU Fab", PatchOwners.NameOf("gpufab.research", Names));
    }

    [Fact]
    public void NameOf_an_unknown_id_is_the_id()
    {
        Assert.Equal("someone.toolkit", PatchOwners.NameOf("someone.toolkit", Names));
    }

    [Fact]
    public void NameOf_takes_the_longest_known_id()
    {
        Assert.Equal("Hello Extra", PatchOwners.NameOf("hello.extra.more", Names));
    }

    [Fact]
    public void NameOf_needs_a_dot_after_a_known_id()
    {
        Assert.Equal("gpufabulous", PatchOwners.NameOf("gpufabulous", Names));
    }

    [Fact]
    public void Shared_lists_a_method_two_mods_patch_with_both_names()
    {
        var shared = PatchOwners.Shared(new[] { Method("Simulation.DailyHardware", "gpufab", "hello") }, Names);

        Assert.Equal(new[] { "GPU Fab", "Hello Mod" }, Assert.Single(shared).Owners);
    }

    [Fact]
    public void Shared_leaves_out_a_method_one_mod_patches()
    {
        Assert.Empty(PatchOwners.Shared(new[] { Method("Simulation.DailyHardware", "gpufab") }, Names));
    }

    [Fact]
    public void Shared_leaves_out_a_method_one_mod_patches_under_two_ids()
    {
        Assert.Empty(PatchOwners.Shared(new[] { Method("Simulation.LoadData", "gpufab", "gpufab.research") }, Names));
    }

    [Fact]
    public void Shared_sorts_by_method()
    {
        var shared = PatchOwners.Shared(new[] { Method("TycoonUI.CityTraits", "gpufab", "hello"), Method("SaveStore.Save", ManagerGuid, "hello") }, Names);

        Assert.Equal(new[] { "SaveStore.Save", "TycoonUI.CityTraits" }, shared.Select(m => m.Method));
    }

    [Fact]
    public void Shared_with_nothing_patched_is_empty()
    {
        Assert.Empty(PatchOwners.Shared(new List<PatchedMethod>(), Names));
    }

    [Fact]
    public void ByOwner_lists_the_methods_of_that_owner_and_its_sub_ids_sorted()
    {
        var methods = PatchOwners.ByOwner(new[] { Method("SaveStore.Save", ManagerGuid), Method("GameBootstrap.BeginSession", ManagerGuid + ".session"), Method("TycoonUI.CityTraits", "gpufab") }, ManagerGuid);

        Assert.Equal(new[] { "GameBootstrap.BeginSession", "SaveStore.Save" }, methods);
    }

    [Fact]
    public void ByOwner_lists_a_method_once_when_it_appears_twice()
    {
        var methods = PatchOwners.ByOwner(new[] { Method("SaveStore.Save", ManagerGuid), Method("SaveStore.Save", ManagerGuid, "hello") }, ManagerGuid);

        Assert.Equal(new[] { "SaveStore.Save" }, methods);
    }
}
