namespace AIMogulMods.Alerts.Core;

public static class AlertText
{
    public static string Line(Alert alert) => alert.Kind switch
    {
        AlertKind.NoResearch => "No research is running.",
        AlertKind.ModelNotInPlan => $"{alert.Subject} is not in any consumer plan.",
        AlertKind.ModelNotOnApi => $"{alert.Subject} is not on the API.",
        AlertKind.LowCash => $"Cash is low, {alert.Subject}.",
        AlertKind.ResearchFinished => $"Research finished: {alert.Subject}.",
        AlertKind.TrainingFinished => $"{alert.Subject} finished training.",
        AlertKind.ConstructionFinished => $"{alert.Subject} is built.",
        AlertKind.ChipDesignFinished => $"Chip design finished: {alert.Subject}.",
        AlertKind.ServersShort => $"Serving pool {alert.Subject} is short of servers.",
        AlertKind.ApiContractsNotServed => $"{alert.Subject} has API contracts but no API deployment.",
        AlertKind.PlanWithoutModel => $"Plan {alert.Subject} has no model serving it.",
        AlertKind.BuyoutOffer => $"{alert.Subject} made a buyout offer.",
        AlertKind.RelayOffer => $"{alert.Subject} is waiting for your answer on a discount.",
        AlertKind.RivalModelAhead => $"{alert.Subject} scores above your best model.",
        _ => alert.Subject,
    };
}
