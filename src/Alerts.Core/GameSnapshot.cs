using System.Collections.Generic;

namespace AIMogulMods.Alerts.Core;

public sealed record GameSnapshot(
    string GameId,
    long Day,
    double Cash,
    double LastMonthCost,
    double LastMonthRevenue,
    IReadOnlyList<ResearchFact>? Research,
    IReadOnlyList<NamedFact>? FinishedResearch,
    IReadOnlyList<ModelFact>? Models,
    IReadOnlyList<NamedFact>? ShortPools,
    IReadOnlyList<NamedFact>? UnservedContracts,
    IReadOnlyList<NamedFact>? PlansWithoutModel,
    IReadOnlyList<NamedFact>? BuyoutOffers,
    IReadOnlyList<NamedFact>? RelayOffers,
    IReadOnlyList<SiteFact>? Sites,
    IReadOnlyList<RivalFact>? RivalModels,
    double? PlayerBestScore,
    IReadOnlyList<NamedFact> FabBuilt,
    IReadOnlyList<NamedFact> DesignsDone,
    IReadOnlyList<NamedFact> AppIncidents,
    IReadOnlyList<NamedFact> AppNews);
