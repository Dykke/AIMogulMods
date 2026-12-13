using System.Collections.Generic;
using AIMogulMods.Alerts.Core;
using AIMogulMods.ModManager.Core;

namespace AIMogulMods.Alerts;

internal static class AlertSettingsSpecs
{
    public const string CashBelowKey = "cash_below";
    public const string MonthsBelowKey = "months_below";

    private static readonly string[] Options = { nameof(AlertMode.Off), nameof(AlertMode.Notify), nameof(AlertMode.Pause) };

    public static IReadOnlyDictionary<string, AlertKind> Kinds { get; } = new Dictionary<string, AlertKind>
    {
        ["no_research"] = AlertKind.NoResearch,
        ["model_not_in_plan"] = AlertKind.ModelNotInPlan,
        ["model_not_on_api"] = AlertKind.ModelNotOnApi,
        ["low_cash"] = AlertKind.LowCash,
        ["research_finished"] = AlertKind.ResearchFinished,
        ["training_finished"] = AlertKind.TrainingFinished,
        ["construction_finished"] = AlertKind.ConstructionFinished,
        ["chip_design_finished"] = AlertKind.ChipDesignFinished,
        ["servers_short"] = AlertKind.ServersShort,
        ["api_not_served"] = AlertKind.ApiContractsNotServed,
        ["plan_without_model"] = AlertKind.PlanWithoutModel,
        ["buyout_offer"] = AlertKind.BuyoutOffer,
        ["relay_offer"] = AlertKind.RelayOffer,
        ["rival_model"] = AlertKind.RivalModelAhead,
        ["app_incident"] = AlertKind.AppIncident,
        ["app_frontier"] = AlertKind.AppFrontier,
    };

    public static IReadOnlyList<SettingSpec> All()
    {
        return new List<SettingSpec>
        {
            Mode("no_research", "No research", "Nothing is being researched. A paused research counts as none."),
            Mode("model_not_in_plan", "Model not in a plan", "A ready or selling model is in no consumer plan."),
            Mode("model_not_on_api", "Model not on the API", "A ready or selling model has its API off while another of your models has it on."),
            Mode("low_cash", "Low cash", "Cash is under the amount below, or covers fewer months than the number below."),
            SettingSpec.Number(CashBelowKey, "Low cash: cash below ($)", 0, 1e12, 1000, AlertSettings.Default.CashBelow, hint: "0 turns this limit off."),
            SettingSpec.Number(MonthsBelowKey, "Low cash: months left below", 0, 120, 1, AlertSettings.Default.MonthsBelow, hint: "Months your cash covers at last month's loss. Negative cash always counts. 0 turns this limit off."),
            Mode("research_finished", "Research finished", "A technology is finished."),
            Mode("training_finished", "Training finished", "A model finished training."),
            Mode("construction_finished", "Construction finished", "A data center, power plant, expansion or GPU fab build is ready."),
            Mode("chip_design_finished", "Chip design finished", "A GPU Fab chip design is done."),
            Mode("servers_short", "Servers short", "A serving pool has a model that gets no servers."),
            Mode("api_not_served", "API contracts not served", "A model has API contracts and no API deployment."),
            Mode("plan_without_model", "Plan without a model", "A consumer plan has no model serving it."),
            Mode("buyout_offer", "Buyout offer", "A company offers to buy yours."),
            Mode("relay_offer", "Relay discount offer", "A relay station asks you for a discount."),
            Mode("rival_model", "Rival model ahead", "A rival overtakes your best language model. Said again only after you have been back in front."),
            Mode("app_incident", "App incidents", "One of your App Studio apps made a mistake or leaked data."),
            Mode("app_frontier", "App frontier warnings", "Rivals are catching up with one of your apps, or work on an app is done. Needs the App Studio mod."),
        };
    }

    private static SettingSpec Mode(string key, string label, string hint) =>
        SettingSpec.Choice(key, label, Options, AlertSettings.Default.ModeOf(Kinds[key]).ToString(), hint: hint);
}
