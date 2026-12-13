using AIMogulMods.ModManager.Core;

namespace AIMogulMods.ModManager;

internal static class ManagerLog
{
    public static void Write(LogLevel level, string text)
    {
        var log = Plugin.Instance.Log;
        switch (level)
        {
            case LogLevel.Error:
                log.LogError(text);
                break;
            case LogLevel.Warn:
                log.LogWarning(text);
                break;
            default:
                log.LogInfo(text);
                break;
        }
    }
}
