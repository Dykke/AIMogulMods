using System;

namespace AIMogulMods.Alerts;

internal static class SaveStoreLoadPatch
{
    private static bool _hasLoggedFailure;

    public static void Postfix()
    {
        try
        {
            AlertRuntime.MarkLoaded();
        }
        catch (Exception e)
        {
            if (_hasLoggedFailure) return;
            _hasLoggedFailure = true;
            AlertRuntime.Log.LogError($"Alerts: noticing a loaded game failed: {e}");
        }
    }
}
