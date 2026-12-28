using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Stone's uppercuts: gain Block, then deal damage equal to all of Kirby's Block.</summary>
public abstract class UppercutCard(decimal block, bool isGolden) : AbilityReplacementCard(2, CardType.Attack, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(block, ValueProp.Move),
        new CalculationBaseVar(0M),
        new ExtraDamageVar(1M),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => BlockOncePlayed(card)),
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    /// <summary>For the number on the card: his Block now, and what the card is about to give.</summary>
    private static decimal BlockOncePlayed(CardModel card)
    {
        if (card.CombatState is not { } combatState) return 0M;
        var kirby = card.Owner.Creature;
        return kirby.Block + Math.Floor(Hook.ModifyBlock(combatState, kirby, card.DynamicVars.Block.BaseValue, ValueProp.Move,
            card, null, out _));
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await DamageCmd.Attack(Owner.Creature.Block).FromCard(this, play).Targeting(play.Target)
            .BeforeDamage(() => StoneFist.Uppercut(play.Target, isGolden))
            .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2M);
}
