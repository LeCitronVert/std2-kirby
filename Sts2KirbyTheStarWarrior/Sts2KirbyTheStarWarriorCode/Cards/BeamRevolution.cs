using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Beam's: deal 9 damage and apply 1 Burnt to all enemies X times. Each hit increases the next one's damage and Burnt by 1 (2).
/// </summary>
public class BeamRevolution() : AbilityReplacementCard(0, CardType.Attack, TargetType.AllEnemies)
{
    private int _hitsDone;

    protected override bool HasEnergyCostX => true;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BurntPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(9M),
        new ExtraDamageVar(1M),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => ((BeamRevolution)card)._hitsDone),
        new PowerVar<BurntPower>(1M),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        _hitsDone = 0;
        // One attack, so that Vigor and the like count for all of its hits
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).WithHitCount(ResolveEnergyXValue()).FromCard(this, play)
            .TargetingAllOpponents(combatState).WithHitFx(null, null, "blunt_attack.mp3")
            .ExecuteBeam(choiceContext, BeamEffects.Zap, async _ =>
            {
                var burnt = DynamicVars["BurntPower"].BaseValue + DynamicVars.ExtraDamage.BaseValue * _hitsDone;
                foreach (var enemy in Enemies.ToList())
                    await PowerCmd.Apply<BurntPower>(choiceContext, enemy, burnt, Owner.Creature, this);
                _hitsDone++;
            });
        _hitsDone = 0;
    }

    protected override void OnUpgrade() => DynamicVars.ExtraDamage.UpgradeValueBy(1M);
}
