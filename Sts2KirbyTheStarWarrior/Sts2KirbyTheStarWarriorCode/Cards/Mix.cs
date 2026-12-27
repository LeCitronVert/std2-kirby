using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Frees the enemies. Choose 1 of 3 random Copy Abilities. (Heal 3 HP.)</summary>
public class Mix() : InhaledEnemyCard(CardType.Skill)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(3M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility];
    protected override (string Trigger, float Delay) Animation => ("Swallow", 0.5f);

    protected override async Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var choices = CopyAbilities.RandomChoices(Owner, 3);
        if (await CopyAbilityCmd.Choose(choiceContext, Owner, choices) is { } ability)
            await CopyAbilityCmd.Gain(choiceContext, Owner, ability);
        if (IsUpgraded) await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
    }
}
