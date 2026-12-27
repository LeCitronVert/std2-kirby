using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Ability Attack, Skill and Power: out of the fight until Kirby gets a Copy Ability
/// (<see cref="AbilityCards"/>), which changes them into one of its cards (each has its own slot). Without a chosen replacement: a random one of
/// the same type and rarity.
/// </summary>
public abstract class WaitingAbilityCard(CardType type) : Sts2KirbyTheStarWarriorCard(0, type, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability];
    public override bool CanBeGeneratedInCombat => false;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility];

    /// <summary>It never does anything by itself.</summary>
    protected override bool IsPlayable => CombatState == null;

    /// <summary>
    /// The cards of its type and rarity. When there are none (no character has Common Powers), of the nearest rarity.
    /// </summary>
    public IReadOnlyList<CardModel> Among(IReadOnlyList<CardModel> cards) => cards.Where(c => c.Type == Type)
        .GroupBy(c => c.Rarity).OrderBy(g => Math.Abs(g.Key - Rarity)).ThenBy(g => g.Key).FirstOrDefault()?.ToList() ?? cards;
}
