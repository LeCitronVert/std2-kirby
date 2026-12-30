using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Beam's: deal 3 damage to a random enemy 9 times. Apply 1 (2) Burnt for each unblocked damage dealt.</summary>
public class BeamBlast() : AbilityReplacementCard(2, CardType.Attack, TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3M, ValueProp.Move), new RepeatVar(9), new PowerVar<BurntPower>(1M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BurntPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars.Repeat.IntValue).FromCard(this, play)
            .TargetingRandomOpponents(combatState).OnlyPlayAnimOnce().WithHitFx(null, null, "blunt_attack.mp3")
            .ExecuteBeam(choiceContext, target => BeamEffects.Shoot(Owner.Creature, target), async hit =>
            {
                foreach (var result in hit.Where(r => r.UnblockedDamage > 0 && r.Receiver.IsHittable))
                    await PowerCmd.Apply<BurntPower>(choiceContext, result.Receiver,
                        result.UnblockedDamage * DynamicVars["BurntPower"].BaseValue, Owner.Creature, this);
            });
    }

    protected override void OnUpgrade() => DynamicVars["BurntPower"].UpgradeValueBy(1M);
}
