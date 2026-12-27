using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Ability Attack, Skill and Power: out of the fight until Kirby gets a Copy Ability
/// (<see cref="AbilityCards"/>), which changes them into one of its cards (each has its own slot).
/// </summary>
public abstract class WaitingAbilityCard(CardType type) : Sts2KirbyTheStarWarriorCard(0, type, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability];
    public override bool CanBeGeneratedInCombat => false;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility];

    /// <summary>It never does anything by itself.</summary>
    protected override bool IsPlayable => CombatState == null;
}
