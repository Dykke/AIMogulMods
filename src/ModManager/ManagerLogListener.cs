using System;
using System.IO;
using System.Linq;
using AIMogulMods.ModManager.Core;
using BepInEx.Logging;
using CoreLevel = AIMogulMods.ModManager.Core.LogLevel;
using BepLevel = BepInEx.Logging.LogLevel;

namespace AIMogulMods.ModManager;

internal sealed class ManagerLogListener : ILogListener
{
    private readonly LogBuffer _lines;
    private readonly ModRegistry _registry;
    private readonly StreamWriter? _file;
    private readonly object _gate = new();

    public ManagerLogListener(LogBuffer lines, string filePath, ModRegistry registry)
    {
        _lines = lines;
        _registry = registry;
        try
        {
            _file = new StreamWriter(filePath, false) { AutoFlush = true };
            _lines.Added += Write;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            FileProblem = e.Message;
        }
    }

    public string? FileProblem { get; }

    public BepLevel LogLevelFilter => BepLevel.All;

    public void LogEvent(object sender, LogEventArgs eventArgs)
    {
        var source = eventArgs.Source.SourceName;
        _lines.Add(LevelFor(eventArgs.Level, source), source, eventArgs.Data?.ToString() ?? "");
    }

    public void Dispose()
    {
        _lines.Added -= Write;
        lock (_gate) _file?.Dispose();
    }

    private CoreLevel LevelFor(BepLevel level, string source)
    {
        if ((level & (BepLevel.Fatal | BepLevel.Error)) != 0) return CoreLevel.Error;
        if ((level & BepLevel.Warning) != 0) return CoreLevel.Warn;
        return _registry.Mods.ToArray().Any(m => m.Info.Name == source) ? CoreLevel.Mod : CoreLevel.Info;
    }

    private void Write(LogLine line)
    {
        lock (_gate)
        {
            try { _file?.WriteLine($"{line.Time:HH:mm:ss} [{line.Level}] {line.Source}: {line.Text}"); }
            catch (IOException) { }
            catch (ObjectDisposedException) { }
        }
    }
}
