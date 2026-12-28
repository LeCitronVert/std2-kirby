using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Paint's: (double the Paint Charge,) deal 10 damage to ALL enemies plus the Paint Charge, and lose Paint.</summary>
public class PaintBlast() : Sts2KirbyTheStarWarriorCard(1, CardType.Attack, CardRarity.Token, TargetType.AllEnemies)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<PaintChargePower>(), KirbyHoverTips.CopyAbility];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(10M),
        new ExtraDamageVar(1M),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((card, _) => card.Owner.Creature.GetPowerAmount<PaintChargePower>()),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).TargetingAllOpponents(combatState)
            .BeforeDamage(() => PaintSplats.Throw(Owner.Creature, Enemies))
            .WithHitFx(null, null, "blunt_attack.mp3").Execute(choiceContext);
        // After the damage, which already counts it twice: the number on the card is then the one that's dealt
        if (IsUpgraded && Owner.Creature.GetPowerAmount<PaintChargePower>() is > 0 and var charge)
            await PowerCmd.Apply<PaintChargePower>(choiceContext, Owner.Creature, charge, Owner.Creature, this);
        // The card can be played without Paint, once taken as a reward
        if (AbilityGauges.Has(Owner, CopyAbilities.Paint)) await CopyAbilityCmd.Lose(Owner);
    }

    protected override void OnUpgrade() => DynamicVars.ExtraDamage.UpgradeValueBy(1M);
}
