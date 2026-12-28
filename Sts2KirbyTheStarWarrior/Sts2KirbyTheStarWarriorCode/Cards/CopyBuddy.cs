using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Multiplayer. Free the inhaled ally. Gain the Copy Ability of their character, and 10 (15) Block each.</summary>
public class CopyBuddy() : InhaledEnemyCard(CardType.Skill)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10M, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility];
    protected override (string Trigger, float Delay) Animation => ("Swallow", 0.5f);

    protected override async Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var ally = InhaledEnemies[0];
        if (CopyAbilities.From(ally) is { } ability) await CopyAbilityCmd.Gain(choiceContext, Owner, ability);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (ally.IsAlive) await CreatureCmd.GainBlock(ally, DynamicVars.Block, play);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(5M);
}
