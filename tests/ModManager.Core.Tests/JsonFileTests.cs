using System.IO;
using Xunit;

namespace AIMogulMods.ModManager.Core.Tests;

public class JsonFileTests
{
    private enum Mood
    {
        Calm,
        Wild,
    }

    private sealed class Moody
    {
        public Mood Mood { get; set; }
    }

    [Fact]
    public void Properties_are_written_in_camel_case()
    {
        Assert.Contains("\"counter\": 4", JsonFile.Serialize(new CounterData { Counter = 4 }));
    }

    [Fact]
    public void Enums_are_written_as_names()
    {
        Assert.Contains("\"mood\": \"Wild\"", JsonFile.Serialize(new Moody { Mood = Mood.Wild }));
    }

    [Fact]
    public void Enums_are_read_from_names()
    {
        Assert.Equal(Mood.Wild, JsonFile.Deserialize<Moody>("{\"mood\":\"Wild\"}")!.Mood);
    }

    [Fact]
    public void A_clone_is_a_separate_object()
    {
        var original = new CounterData { Counter = 4 };

        Assert.NotSame(original, JsonFile.Clone(original));
    }

    [Fact]
    public void A_clone_has_the_same_values()
    {
        Assert.Equal(4, JsonFile.Clone(new CounterData { Counter = 4 }).Counter);
    }

    [Fact]
    public void An_atomic_write_creates_the_folder()
    {
        using var dir = new TempDir();
        var path = Path.Combine(dir.Path, "deeper", "file.json");
        JsonFile.WriteAtomic(path, "{}");

        Assert.True(File.Exists(path));
    }

    [Fact]
    public void An_atomic_write_leaves_no_temp_file()
    {
        using var dir = new TempDir();
        JsonFile.WriteAtomic(dir.File("file.json"), "{}");

        Assert.Empty(Directory.GetFiles(dir.Path, "*.tmp"));
    }
}
