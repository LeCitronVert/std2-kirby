using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Swallow, Star Bullet and their stronger versions: made by <see cref="InhaleCmd"/> for the enemies it inhaled, which
/// they free. Also an ally: Copy Buddy and Buddy Bullet. Exhausted as soon as those enemies are all free (<see cref="InhaledPower.Free"/>).
/// </summary>
public abstract class InhaledEnemyCard(CardType type) :
    Sts2KirbyTheStarWarriorCard(0, type, CardRarity.Token, TargetType.Self)
{
    /// <summary>The enemies in Kirby's mouth this card is for, front to back. Copies of the card share them.</summary>
    public IReadOnlyList<Creature> InhaledEnemies { get; set; } = [];

    public bool HoldsAnEnemy => InhaledEnemies.Any(e => e.HasPower<InhaledPower>());

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override bool IsPlayable => CombatState == null || HoldsAnEnemy;

    /// <summary>Kirby's animation when playing it, and how long before the enemy is out.</summary>
    protected abstract (string Trigger, float Delay) Animation { get; }

    protected sealed override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        // Replays: the enemies are already free, but the effect still happens
        if (InhaledEnemies.Count == 0) return;
        SfxCmd.Play(Owner.Character.CastSfx);
        await CreatureCmd.TriggerAnim(Owner.Creature, Animation.Trigger, Animation.Delay);
        foreach (var enemy in InhaledEnemies)
            if (enemy.GetPower<InhaledPower>() is { } inhaled) await inhaled.Free(choiceContext);
        await AfterFreed(choiceContext, play);
    }

    protected abstract Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play);
}
