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
/// end of Kirby's turn (before it acts, and before Team Attack). Neither buff nor debuff, so that Artifact doesn't stop Inhale.
/// </summary>
public class InhaledPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Single;

    public override bool ShouldAllowHitting(Creature creature) => creature != Owner;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        InhaledVisuals.Pull(Owner, applier);
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        InhaledVisuals.Release(oldOwner);
        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEndEarly(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || Applier == null || !participants.Contains(Applier)) return;
        await CreatureCmd.TriggerAnim(Applier, "Spit", 0.2f);
        await Free(choiceContext);
    }

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature == Owner || creature == Applier) await Free(choiceContext);
    }

    /// <summary>Lets the enemy out and Exhausts the cards made for it, wherever they are, unless they still hold another one.</summary>
    public async Task Free(PlayerChoiceContext choiceContext)
    {
        var enemy = Owner;
        var cards = Applier?.Player?.PlayerCombatState?.AllCards.OfType<InhaledEnemyCard>()
            .Where(c => c.InhaledEnemies.Contains(enemy) && c.Pile?.Type is not (PileType.Exhaust or PileType.Play)).ToList();
        await PowerCmd.Remove(this);
        foreach (var card in (cards ?? []).Where(c => !c.HoldsAnEnemy)) await CardCmd.Exhaust(choiceContext, card);
    }
}
