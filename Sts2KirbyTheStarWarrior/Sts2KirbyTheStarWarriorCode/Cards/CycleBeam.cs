using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Beam's: deal 4 damage to the frontmost enemy 3 times. The enemies behind it take the unblocked damage (all of the damage) too.
/// </summary>
public class CycleBeam() : AbilityReplacementCard(2, CardType.Attack, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4M, ValueProp.Move), new RepeatVar(3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (Enemies.FirstOrDefault() is not { } front) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars.Repeat.IntValue).FromCard(this, play)
            .Targeting(front).WithHitFx(null, null, "blunt_attack.mp3")
            .ExecuteBeam(choiceContext, target => BeamEffects.Shoot(Owner.Creature, target), async hit =>
            {
                var echo = hit.Where(result => result.Receiver == front)
                    .Sum(result => IsUpgraded ? result.TotalDamage : result.UnblockedDamage);
                var behind = Enemies.Where(enemy => enemy != front).ToList();
                if (echo <= 0 || behind.Count == 0) return;
                // Unpowered: this damage already counts Strength, Vulnerable...
                await CreatureCmd.Damage(choiceContext, behind, echo, ValueProp.Unpowered, Owner.Creature, this, play);
            });
    }
}
