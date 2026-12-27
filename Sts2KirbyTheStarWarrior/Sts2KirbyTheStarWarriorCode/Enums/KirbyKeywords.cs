using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

public static class KirbyKeywords
{
    /// <summary>Changes into another card while Kirby has a Copy Ability (<see cref="Abilities.AbilityCards"/>).</summary>
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Ability;
}
