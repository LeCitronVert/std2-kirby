using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Free the inhaled enemy. Gain its Copy Ability. (Heal 1 HP.)</summary>
public class Swallow() : InhaledEnemyCard(CardType.Skill)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(1M)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility];

    protected override (string Trigger, float Delay) Animation => ("Swallow", 0.5f);

    protected override async Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CopyAbilities.From(InhaledEnemies[0]) is { } ability)
            await CopyAbilityCmd.Gain(choiceContext, Owner, CopyAbilities.Roll(ability, Owner));
        if (IsUpgraded) await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
    }
}
