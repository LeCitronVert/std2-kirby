using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>What Beam's attacks share.</summary>
public static class BeamAttackExtensions
{
    /// <summary>
    /// Starts an effect on each enemy hit (Ultra Charge can change which ones), and deals the damage when it lands.
    /// What a hit does afterwards comes before the next hit's damage.
    /// </summary>
    public static async Task<AttackCommand> ExecuteBeam(this AttackCommand attack, PlayerChoiceContext choiceContext,
        Action<Creature> effect, Func<IReadOnlyList<DamageResult>, Task>? afterHit = null)
    {
        var handledHits = 0;
        attack.WithHitVfxNode(target =>
        {
            effect(target);
            return null;
        });
        attack.BeforeDamage(async () =>
        {
            await HandleNewHits();
            await Cmd.Wait(BeamEffects.HitTime);
        });
        await attack.Execute(choiceContext);
        await HandleNewHits();
        return attack;

        async Task HandleNewHits()
        {
            if (afterHit == null) return;
            foreach (var hit in attack.Results.Skip(handledHits).ToList())
            {
                handledHits++;
                await afterHit(hit);
            }
        }
    }
}
