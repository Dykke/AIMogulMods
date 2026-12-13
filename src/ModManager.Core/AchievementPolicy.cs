namespace AIMogulMods.ModManager.Core;

internal static class AchievementPolicy
{
    public static bool ShouldBlock(bool blockAchievements, bool isAnyModEnabled, int unmanagedPluginCount) =>
        blockAchievements && (isAnyModEnabled || unmanagedPluginCount > 0);
}
