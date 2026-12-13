namespace AIMogulMods.ModManager.Core;

internal interface IRemovalHost
{
    void Save();
    bool BackUp(string savePath, string modId);
    bool IsOn(string modId);
    void Switch(string modId, bool isOn);
    void Load(string savePath);
    void Report(bool isDone, string modId, string detail);
}
