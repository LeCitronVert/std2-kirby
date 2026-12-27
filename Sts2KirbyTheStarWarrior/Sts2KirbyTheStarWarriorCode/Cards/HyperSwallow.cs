using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Ability. Frees the enemies. Choose one of their Copy Abilities. Heal 2 (4) HP.</summary>
public class HyperSwallow() : InhaledEnemyCard(CardType.Skill)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability, ..base.CanonicalKeywords];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(2M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility];
    protected override (string Trigger, float Delay) Animation => ("Swallow", 0.5f);

    protected override async Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var choices = InhaledEnemies.Select(CopyAbilities.From).OfType<CopyAbility>()
            .Select(ability => CopyAbilities.Roll(ability, Owner)).Distinct().ToList();
        if (await CopyAbilityCmd.Choose(choiceContext, Owner, choices) is { } ability)
            await CopyAbilityCmd.Gain(choiceContext, Owner, ability);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(2M);
}
