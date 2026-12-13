using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AIMogulMods.ModManager.Core;

public sealed class ModSaveFile<T> where T : class, IVersioned
{
    public const long DefaultMaxBytes = 1024 * 1024;

    private readonly Func<T, string?> _check;
    private readonly Func<T, T>? _upgrade;
    private readonly HashSet<string> _blocked = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _gate = new();

    public ModSaveFile(string modId, int currentVersion, Func<T, string?> check, Func<T, T>? upgrade = null, string? suffix = null, long maxBytes = DefaultMaxBytes)
    {
        if (currentVersion < 1) throw new ArgumentException("The version of the data starts at 1", nameof(currentVersion));
        if (maxBytes < 1) throw new ArgumentException("The size limit must be above zero", nameof(maxBytes));

        var chosen = suffix ?? "." + modId.ToLowerInvariant();
        if (!SaveSuffix.IsAllowed(chosen))
            throw new ArgumentException($"The suffix '{chosen}' is not allowed: use a dot, then 1 to 32 lower case letters, digits, '_' or '-', and not a name the game's own files use", nameof(suffix));

        CurrentVersion = currentVersion;
        MaxBytes = maxBytes;
        Suffix = chosen;
        _check = check;
        _upgrade = upgrade;
    }

    public int CurrentVersion { get; }

    public long MaxBytes { get; }

    public string Suffix { get; }

    public string PathFor(string savePath) => savePath + Suffix;

    public ModSaveRead<T> Read(string savePath)
    {
        var path = PathFor(savePath);
        if (!File.Exists(path)) return new ModSaveRead<T>(null, null, false);

        var name = Path.GetFileName(path);
        string reason;
        try
        {
            var length = new FileInfo(path).Length;
            if (length > MaxBytes) reason = $"{name} is {length} bytes, over the limit of {MaxBytes} bytes";
            else if (Judge(name, JsonFile.Deserialize<T>(File.ReadAllText(path)), out var data, out var why)) return new ModSaveRead<T>(data, null, false);
            else reason = why;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            lock (_gate) _blocked.Add(Path.GetFullPath(path));
            return new ModSaveRead<T>(null, $"{name} could not be opened ({e.Message}); started empty and the file is left as it is", true);
        }
        catch (Exception e)
        {
            reason = $"{name} could not be read ({e.Message})";
        }
        return new ModSaveRead<T>(null, SetAside(path, name, reason), false);
    }

    public bool Write(string savePath, T data)
    {
        if (data.Version != CurrentVersion) throw new InvalidOperationException($"The data to save has version {data.Version}, this file writes version {CurrentVersion}");

        var path = PathFor(savePath);
        lock (_gate)
        {
            if (_blocked.Contains(Path.GetFullPath(path))) return false;
        }

        var json = JsonFile.Serialize(data);
        var size = Encoding.UTF8.GetByteCount(json);
        if (size > MaxBytes) throw new InvalidOperationException($"The data to save is {size} bytes, over the limit of {MaxBytes} bytes, so it was not written");

        JsonFile.WriteAtomic(path, json);
        return true;
    }

    public bool Clear(string savePath)
    {
        var path = PathFor(savePath);
        lock (_gate)
        {
            if (_blocked.Contains(Path.GetFullPath(path))) return false;
        }

        File.Delete(path);
        return true;
    }

    public int Remove(string savePath) => SaveSuffix.RemoveFiles(savePath, Suffix);

    private bool Judge(string name, T? read, out T? data, out string reason)
    {
        data = null;
        reason = "";
        if (read == null || read.Version <= 0)
        {
            reason = $"{name} has no version";
            return false;
        }
        if (read.Version > CurrentVersion)
        {
            reason = $"{name} was written by a newer mod version ({read.Version})";
            return false;
        }

        var current = read;
        if (read.Version < CurrentVersion && _upgrade != null)
        {
            try
            {
                current = _upgrade(read);
            }
            catch (Exception e)
            {
                reason = $"{name} could not be upgraded from version {read.Version} ({e.Message})";
                return false;
            }
            if (current == null)
            {
                reason = $"{name} could not be upgraded from version {read.Version} (the upgrade gave nothing)";
                return false;
            }
        }

        string? problem;
        try
        {
            problem = _check(current);
        }
        catch (Exception e)
        {
            problem = $"the check failed: {e.Message}";
        }
        if (problem != null)
        {
            reason = $"{name} was refused ({problem})";
            return false;
        }

        data = current;
        return true;
    }

    private string SetAside(string path, string name, string reason)
    {
        var bad = $"{path}.bad-{DateTime.Now:yyyyMMddHHmmssfff}";
        try
        {
            File.Move(path, bad, true);
            return $"{reason}; kept as {Path.GetFileName(bad)} and started empty";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            lock (_gate) _blocked.Add(Path.GetFullPath(path));
            return $"{reason}; it could not be set aside ({e.Message}), so it is left as it is and started empty";
        }
    }
}
