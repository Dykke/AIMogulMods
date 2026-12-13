using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AIMogulMods.ModManager.Core;

public static class JsonFile
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public static string Serialize<T>(T data) => JsonSerializer.Serialize(data, Options);

    public static T? Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, Options);

    public static T Clone<T>(T data) => JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(data, Options), Options)!;

    public static void WriteAtomic(string path, string text)
    {
        var folder = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

        var temp = path + ".tmp";
        File.WriteAllText(temp, text);
        File.Move(temp, path, true);
    }
}
