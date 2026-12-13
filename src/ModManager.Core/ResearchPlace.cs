namespace AIMogulMods.ModManager.Core;

public sealed record ResearchPlace
{
    private ResearchPlace(ResearchPlaceKind kind) => Kind = kind;

    public ResearchPlaceKind Kind { get; private init; }
    public string LineId { get; private init; } = "";
    public string LineName { get; private init; } = "";
    public string BranchId { get; private init; } = "";
    public string BranchName { get; private init; } = "";
    public string MajorId { get; private init; } = "";

    public static ResearchPlace ExistingLine(string lineId) =>
        new(ResearchPlaceKind.ExistingLine) { LineId = lineId };

    public static ResearchPlace NewLine(string branchId, string lineId, string lineName) =>
        new(ResearchPlaceKind.NewLine) { BranchId = branchId, LineId = lineId, LineName = lineName };

    public static ResearchPlace ModsBranch(string lineId, string lineName) =>
        new(ResearchPlaceKind.ModsBranch) { LineId = lineId, LineName = lineName };

    public static ResearchPlace OwnBranch(string branchId, string branchName, string lineId, string lineName) =>
        new(ResearchPlaceKind.OwnBranch) { BranchId = branchId, BranchName = branchName, LineId = lineId, LineName = lineName };

    public static ResearchPlace Under(string majorId) =>
        new(ResearchPlaceKind.Under) { MajorId = majorId };
}
