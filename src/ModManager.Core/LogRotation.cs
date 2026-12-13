using System;
using System.IO;

namespace AIMogulMods.ModManager.Core;

internal static class LogRotation
{
    public static string PreviousOf(string path) =>
        Path.Combine(Path.GetDirectoryName(path) ?? "", Path.GetFileNameWithoutExtension(path) + "-prev" + Path.GetExtension(path));

    public static void Keep(string path)
    {
        try
        {
            if (File.Exists(path)) File.Move(path, PreviousOf(path), true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }
}
