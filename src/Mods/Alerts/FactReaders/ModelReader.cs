using System.Collections.Generic;
using AIMogulMods.Alerts.Core;
using AITycoon.Core;

namespace AIMogulMods.Alerts.FactReaders;

internal static class ModelReader
{
    public static IReadOnlyList<ModelFact> Read(Company me)
    {
        var facts = new List<ModelFact>();
        for (var i = 0; i < me.models.Count; i++)
        {
            var model = me.models[i];
            facts.Add(new ModelFact(model.id, model.name, Stage(model.status), IsInPlan(me, model), model.api != null && model.api.enabled));
        }
        return facts;
    }

    public static bool IsOnSale(ModelStatus status) => status == ModelStatus.Ready || status == ModelStatus.Selling;

    private static ModelStage Stage(ModelStatus status)
    {
        if (status == ModelStatus.Training) return ModelStage.Training;
        if (status == ModelStatus.Evaluating) return ModelStage.Evaluating;
        return IsOnSale(status) ? ModelStage.OnSale : ModelStage.Gone;
    }

    private static bool IsInPlan(Company me, AIModel model)
    {
        for (var i = 0; i < me.plans.Count; i++)
        {
            var plan = me.plans[i];
            if (plan.closing) continue;
            var terms = plan.terms;
            for (var m = 0; terms.models != null && m < terms.models.Count; m++)
                if (terms.models[m].modelId == model.id) return true;
            for (var k = 0; terms.allowances != null && k < terms.allowances.Count; k++)
                if (terms.allowances[k].kind == model.kind) return true;
        }
        return false;
    }
}
