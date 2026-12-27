using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>
/// On an enemy in Kirby's mouth (the applier): it can't be targeted or hit. Freed by Swallow or Star Bullet, or at the
/// end of Kirby's turn (before it acts). Neither buff nor debuff, so that Artifact doesn't stop Inhale.
/// </summary>
public class InhaledPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Single;

    public override bool ShouldAllowHitting(Creature creature) => creature != Owner;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        InhaledVisuals.Fade(Owner, inhaled: true);
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        InhaledVisuals.Fade(oldOwner, inhaled: false);
        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && Applier != null && participants.Contains(Applier)) await Free(choiceContext);
    }

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature == Owner || creature == Applier) await Free(choiceContext);
    }

    /// <summary>Lets the enemy out and Exhausts the Swallow and Star Bullet made for it, wherever they are.</summary>
    public async Task Free(PlayerChoiceContext choiceContext)
    {
        var enemy = Owner;
        var cards = Applier?.Player?.PlayerCombatState?.AllCards.OfType<InhaledEnemyCard>()
            .Where(c => c.InhaledEnemy == enemy && c.Pile?.Type is not (PileType.Exhaust or PileType.Play)).ToList();
        await PowerCmd.Remove(this);
        foreach (var card in cards ?? []) await CardCmd.Exhaust(choiceContext, card);
    }
}
