using System;
using System.IO;

namespace AIMogulMods.ModManager.Core;

internal sealed class ModSaveBinding<T, TContext> : IModSaveBinding<TContext> where T : class, IVersioned
{
    private readonly string _modId;
    private readonly ModSaveFile<T> _file;
    private readonly Func<TContext, T?> _capture;
    private readonly Action<TContext, T?> _apply;
    private readonly Action<LogLevel, string> _log;

    public ModSaveBinding(string modId, ModSaveFile<T> file, Func<TContext, T?> capture, Action<TContext, T?> apply, Action<LogLevel, string> log)
    {
        _modId = modId;
        _file = file;
        _capture = capture;
        _apply = apply;
        _log = log;
    }

    public void Save(string savePath, TContext context)
    {
        var data = _capture(context);
        var isDone = data == null ? _file.Clear(savePath) : _file.Write(savePath, data);
        if (!isDone) _log(LogLevel.Warn, $"{_modId}: {Path.GetFileName(_file.PathFor(savePath))} could not be opened earlier, so it was left as it is and this save has no new data of the mod");
    }

    public void Load(string savePath, TContext context)
    {
        var read = _file.Read(savePath);
        if (read.Problem != null) _log(LogLevel.Warn, $"{_modId}: {read.Problem}");
        _apply(context, read.Data);
    }

    public void Reset(TContext context) => _apply(context, null);

    public void Remove(string savePath)
    {
        var removed = _file.Remove(savePath);
        if (removed > 0) _log(LogLevel.Info, $"{_modId}: the game deleted {Path.GetFileName(savePath)}, removed {removed} file(s) of the mod that belonged to it");
    }
}
