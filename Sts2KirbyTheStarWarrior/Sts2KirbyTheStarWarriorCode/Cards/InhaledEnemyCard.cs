using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Swallow and Star Bullet: made by <see cref="Inhale"/> for one inhaled enemy, which they free. Exhausted as soon as
/// that enemy is free (<see cref="InhaledPower.Free"/>).
/// </summary>
public abstract class InhaledEnemyCard(CardType type) :
    Sts2KirbyTheStarWarriorCard(0, type, CardRarity.Token, TargetType.Self)
{
    /// <summary>The enemy in Kirby's mouth this card is for. Copies of the card share it.</summary>
    public Creature? InhaledEnemy { get; set; }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override bool IsPlayable => CombatState == null || InhaledEnemy?.HasPower<InhaledPower>() == true;

    protected sealed override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        // Replays: the enemy is already free, but the effect still happens
        if (InhaledEnemy is not { } enemy) return;
        if (enemy.GetPower<InhaledPower>() is { } inhaled) await inhaled.Free(choiceContext);
        await AfterFreed(choiceContext, play, enemy);
    }

    protected abstract Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play, Creature enemy);
}
