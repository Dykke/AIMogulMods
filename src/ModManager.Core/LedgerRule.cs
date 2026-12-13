namespace AIMogulMods.ModManager.Core;

internal static class LedgerRule
{
    public static string? Refusal(double amount, string category)
    {
        if (double.IsNaN(amount) || double.IsInfinity(amount)) return "the amount is not a finite number";
        if (string.IsNullOrWhiteSpace(category)) return "the line has no category";
        return null;
    }

    public static double CashToAdd(bool isPosted, double cashBefore, double cashAfter, double amount) =>
        isPosted || cashAfter != cashBefore ? 0 : amount;
}
