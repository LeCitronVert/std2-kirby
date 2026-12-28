using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Fighter's X cards: one hit that deals an amount of damage for each energy. Mighty.</summary>
public abstract class ForceBlastCard(decimal damagePerEnergy, decimal upgrade, float shotScale) :
    Sts2KirbyTheStarWarriorCard(0, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Mighty];
    protected override bool HasEnergyCostX => true;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<VigorPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0M),
        new ExtraDamageVar(damagePerEnergy),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => CurrentX(card)),
    ];

    /// <summary>What X would be if it was played now, for the number on the card.</summary>
    private static int CurrentX(CardModel card) => card.Owner.PlayerCombatState is { } combat && card.CombatState is { } combatState
        ? Hook.ModifyXValue(combatState, card, combat.Energy) : 0;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.ExtraDamage.BaseValue * ResolveEnergyXValue()).FromCard(this, play)
            .Targeting(play.Target).BeforeDamage(() => FighterFire.Shoot(Owner.Creature, play.Target, shotScale))
            .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.ExtraDamage.UpgradeValueBy(upgrade);
}
