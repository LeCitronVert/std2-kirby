using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>How much a card relies on what only its mod has (powers, keywords, values), to pick one that works for Kirby.</summary>
public static class ModContent
{
    private static readonly Dictionary<ModelId, int> Counts = [];

    /// <summary>Its hover tips and dynamic vars that aren't the base game's. The same for every player.</summary>
    public static int CountIn(CardModel card)
    {
        if (!Counts.TryGetValue(card.Id, out var count))
            Counts[card.Id] = count = card.HoverTips.Count(tip => IsModId(tip.Id)) + card.DynamicVars.Values.Count(IsModVar);
        return count;
    }

    /// <summary>BaseLib puts "(MOD)-" in front of the IDs and text keys of every mod.</summary>
    private static bool IsModId(string id) => id.Contains('-');

    /// <summary>Also a PowerVar of a mod's power.</summary>
    private static bool IsModVar(DynamicVar variable) =>
        IsModType(variable.GetType()) || variable.GetType().GetGenericArguments().Any(IsModType) || IsModId(variable.Name);

    private static bool IsModType(Type type) => type.Assembly != typeof(CardModel).Assembly;
}
