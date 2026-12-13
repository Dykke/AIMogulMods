using System;
using System.Collections.Generic;
using System.Linq;
using AITycoon.Core;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace AIMogulMods.ModManager;

internal static class ResearchRemoval
{
    public static string Run(Simulation sim, ICollection<string> ids)
    {
        bool IsTheirs(string? id) => id != null && ids.Contains(id);

        var companies = sim.State.companies;
        int touched = 0, finished = 0, running = 0, queued = 0, results = 0, onModels = 0;
        for (var i = 0; i < companies.Count; i++)
        {
            var company = companies[i];
            var jobs = RemoveWhere(company.research, job => IsTheirs(job.techId));
            var held = RemoveWhere(company.technologies, tech => IsTheirs(tech.techId));
            var queue = RemoveWhere(company.researchQueue, IsTheirs);
            var done = RemoveWhere(company.researchResults, result => IsTheirs(result.techId));
            var models = CleanModels(company, IsTheirs);
            if (jobs > 0)
            {
                sim.AssignStaff(company);
                sim.ShareResearchCompute(company);
            }
            running += jobs;
            finished += held;
            queued += queue;
            results += done;
            onModels += models;
            if (jobs + held + queue + done + models > 0) touched++;
        }
        return $"{touched} companies ({finished} finished, {running} running, {queued} queued, {results} results, {onModels} on models)";
    }

    private static int CleanModels(Company company, Func<string?, bool> isTheirs)
    {
        var removed = 0;
        for (var i = 0; i < company.models.Count; i++)
        {
            var model = company.models[i];
            if (model.technologyIds == null) continue;
            var all = ((IEnumerable<string>)model.technologyIds).ToArray();
            var kept = all.Where(id => !isTheirs(id)).ToArray();
            if (kept.Length == all.Length) continue;
            removed += all.Length - kept.Length;
            model.technologyIds = new Il2CppStringArray(kept);
        }
        return removed;
    }

    private static int RemoveWhere<T>(Il2CppSystem.Collections.Generic.List<T>? list, Func<T, bool> isMatch)
    {
        var removed = 0;
        for (var i = (list?.Count ?? 0) - 1; i >= 0; i--)
        {
            if (!isMatch(list![i])) continue;
            list.RemoveAt(i);
            removed++;
        }
        return removed;
    }
}
