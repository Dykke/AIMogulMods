using System;
using System.Globalization;

namespace AIMogulMods.ModManager.Core;

internal sealed record SaveBackup(
    string RunId,
    bool IsBeforeMods,
    string SaveName,
    string Company,
    string GameDate,
    DateTime TakenAt,
    long Bytes,
    string Folder,
    string RemovedMod = "")
{
    private const string StampFormat = "yyyyMMdd_HHmmss";

    public DateTime? RunStarted =>
        RunId.Length >= StampFormat.Length
        && DateTime.TryParseExact(RunId.Substring(0, StampFormat.Length), StampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var started)
            ? started
            : null;
}
