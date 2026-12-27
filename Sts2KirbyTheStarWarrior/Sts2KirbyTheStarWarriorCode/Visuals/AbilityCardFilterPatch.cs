using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Adds <see cref="AbilityCardFilter"/> to the compendium's card library.</summary>
[HarmonyPatch(typeof(NCardLibrary))]
public static class AbilityCardFilterPatch
{
    private static readonly ConditionalWeakTable<NCardLibrary, AbilityCardFilter> Filters = new();

    [HarmonyPostfix, HarmonyPatch("_Ready")]
    public static void AddFilter(NCardLibrary __instance,
        Dictionary<NCardPoolFilter, Func<CardModel, bool>> ____poolFilters) =>
        Filters.Add(__instance, new AbilityCardFilter(__instance, ____poolFilters));

    /// <summary>Runs whenever a filter changes, and when the screen opens.</summary>
    [HarmonyPostfix, HarmonyPatch("UpdateFilter")]
    public static void Refresh(NCardLibrary __instance)
    {
        if (Filters.TryGetValue(__instance, out var filter)) filter.Refresh();
    }
}
