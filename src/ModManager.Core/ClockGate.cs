using System;

namespace AIMogulMods.ModManager.Core;

internal sealed class ClockGate
{
    private readonly object _gate = new();
    private DateTime? _lastDay;
    private (int Year, int Month)? _lastMonth;

    public bool TryDaily(DateTime date)
    {
        lock (_gate)
        {
            if (_lastDay == date.Date) return false;
            _lastDay = date.Date;
            return true;
        }
    }

    public bool TryMonthly(DateTime date)
    {
        lock (_gate)
        {
            var month = (date.Year, date.Month);
            if (_lastMonth == month) return false;
            _lastMonth = month;
            return true;
        }
    }

    public void Reset()
    {
        lock (_gate)
        {
            _lastDay = null;
            _lastMonth = null;
        }
    }
}
