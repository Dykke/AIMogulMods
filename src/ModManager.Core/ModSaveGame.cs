using System;

namespace AIMogulMods.ModManager.Core;

internal sealed class ModSaveGame<TContext>
{
    private readonly ModHandlers<IModSaveBinding<TContext>> _bindings;
    private readonly object _gate = new();
    private Action<IModSaveBinding<TContext>>? _give;
    private string _given = "";

    public ModSaveGame(Func<string, bool> isRunning, Action<LogLevel, string> log) => _bindings = new(isRunning, log);

    public void Add(string modId, IModSaveBinding<TContext> binding)
    {
        lock (_gate)
        {
            var isFirst = !_bindings.Has(modId);
            _bindings.Set(modId, binding);
            var give = _give;
            if (isFirst && give != null) _bindings.Only(modId, _given, (_, added) => give(added));
        }
    }

    public void Load(string savePath, TContext context) => Give("load", binding => binding.Load(savePath, context));

    public void NewGame(TContext context) => Give("new game", binding => binding.Reset(context));

    public bool Has(string modId)
    {
        lock (_gate) return _bindings.Has(modId);
    }

    public void Reset(string modId, TContext context) => _bindings.Only(modId, "removal", (_, binding) => binding.Reset(context));

    public void Save(string operation, string savePath, TContext context) => _bindings.Each(operation, (_, binding) => binding.Save(savePath, context));

    public void Delete(string savePath) => _bindings.EachRegistered("delete", (_, binding) => binding.Remove(savePath));

    private void Give(string operation, Action<IModSaveBinding<TContext>> give)
    {
        lock (_gate)
        {
            _give = give;
            _given = operation;
            _bindings.EachRegistered(operation, (_, binding) => give(binding));
        }
    }
}
