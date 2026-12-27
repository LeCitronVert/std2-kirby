using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Only with a Copy Ability. Discard it, and deal 30 (40) damage to ALL enemies, minus 10 for each Ouch!.</summary>
public class NormalBeam() : Sts2KirbyTheStarWarriorCard(0, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility, HoverTipFactory.FromPower<OuchPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(30M),
        new ExtraDamageVar(-10M),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((card, _) => card.Owner.Creature.GetPowerAmount<OuchPower>()),
    ];

    protected override bool IsPlayable => CombatState == null || CopyAbilityState.Ability(Owner) != null;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).TargetingAllOpponents(combatState)
            .WithHitFx("vfx/vfx_attack_blunt").SpawningHitVfxOnEachCreature().Execute(choiceContext);
        await CopyAbilityCmd.Lose(Owner); // Last: it takes the Ouch! with it
    }

    protected override void OnUpgrade() => DynamicVars.CalculationBase.UpgradeValueBy(10M);
}
