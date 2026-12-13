namespace AIMogulMods.ModManager.Core;

internal interface IModSaveBinding<in TContext>
{
    void Save(string savePath, TContext context);

    void Load(string savePath, TContext context);

    void Reset(TContext context);

    void Remove(string savePath);
}
