using System;
using System.Reflection;
using AIMogulMods.ModManager.Core;
using AITycoon.Core;
using HarmonyLib;

namespace AIMogulMods.ModManager;

public static class ModLedger
{
    private static MethodInfo? _ledger;
    private static bool _isResolved;
    private static bool _hasLoggedFailure;
    private static bool _hasLoggedRefusal;

    public static void Post(Simulation sim, Company company, double amount, string category, bool isOperating)
    {
        var refusal = LedgerRule.Refusal(amount, category);
        if (refusal != null)
        {
            if (_hasLoggedRefusal) return;
            _hasLoggedRefusal = true;
            ManagerLog.Write(LogLevel.Warn, $"Mod ledger: a line was refused, {refusal}; later refusals are not logged");
            return;
        }

        var before = company.cash;
        var isPosted = TryPost(sim, company, amount, category, isOperating);
        var after = company.cash;
        company.cash = after + LedgerRule.CashToAdd(isPosted, before, after, amount);
    }

    private static bool TryPost(Simulation sim, Company company, double amount, string category, bool isOperating)
    {
        if (!_isResolved)
        {
            _isResolved = true;
            _ledger = AccessTools.Method(typeof(Simulation), "Ledger", new[] { typeof(Company), typeof(double), typeof(string), typeof(bool) });
            if (_ledger == null) ManagerLog.Write(LogLevel.Warn, "Mod ledger: Simulation.Ledger not found, mod money reaches the player's cash but not the ledger");
        }
        if (_ledger == null) return false;

        try
        {
            _ledger.Invoke(sim, new object[] { company, amount, category, isOperating });
            return true;
        }
        catch (Exception e)
        {
            if (!_hasLoggedFailure)
            {
                _hasLoggedFailure = true;
                ManagerLog.Write(LogLevel.Error, $"Mod ledger: posting to the ledger failed, the cash is changed without a ledger line, later failures are not logged: {e}");
            }
            return false;
        }
    }
}
