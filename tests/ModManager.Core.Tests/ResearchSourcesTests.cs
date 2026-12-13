using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using static AIMogulMods.ModManager.Core.Tests.ResearchFake;

namespace AIMogulMods.ModManager.Core.Tests;

public class ResearchSourcesTests
{
    [Fact]
    public void A_list_that_registers_another_list_while_read_still_gives_its_items()
    {
        var sources = new List<(string, Func<IReadOnlyList<ResearchItem>>)>();
        sources.Add(("a", () =>
        {
            sources.Add(("late", () => Array.Empty<ResearchItem>()));
            return new[] { Item("x", ResearchPlace.ExistingLine("training")) };
        }));

        var items = ResearchSources.Collect(sources, (_, _) => { });

        Assert.Equal("a", items.Single().ModId);
    }

    [Fact]
    public void A_list_that_throws_is_left_out_and_the_others_are_kept()
    {
        var sources = new (string, Func<IReadOnlyList<ResearchItem>>)[]
        {
            ("bad", () => throw new InvalidOperationException("broken")),
            ("good", () => new[] { Item("x", ResearchPlace.ExistingLine("training")) }),
        };

        var items = ResearchSources.Collect(sources, (_, _) => { });

        Assert.Equal("good", items.Single().ModId);
    }

    [Fact]
    public void A_list_that_is_null_or_holds_null_adds_nothing_for_it()
    {
        var sources = new (string, Func<IReadOnlyList<ResearchItem>>)[]
        {
            ("none", () => null!),
            ("hole", () => new ResearchItem[] { null! }),
            ("good", () => new[] { Item("x", ResearchPlace.ExistingLine("training")) }),
        };

        var items = ResearchSources.Collect(sources, (_, _) => { });

        Assert.Equal("good", items.Single().ModId);
    }
}
