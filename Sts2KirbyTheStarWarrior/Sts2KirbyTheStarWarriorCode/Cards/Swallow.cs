using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Free the inhaled enemy. Gain its Copy Ability. (Remove 1 Ouch!.)</summary>
public class Swallow() : InhaledEnemyCard(CardType.Skill)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Ouch", 1M)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [KirbyHoverTips.CopyAbility, HoverTipFactory.FromPower<OuchPower>()];

    protected override async Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play, Creature enemy)
    {
        if (CopyAbilities.From(enemy) is { } ability) await CopyAbilityCmd.Gain(choiceContext, Owner, ability);
        if (IsUpgraded) await CopyAbilityCmd.RemoveOuch(choiceContext, Owner, DynamicVars["Ouch"].IntValue);
    }
}
