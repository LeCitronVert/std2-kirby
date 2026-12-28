using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Friends;

/// <summary>
/// On the Kirby that Call Friend! brought. He takes the unblocked attack damage meant for his owner, and plays a random card
/// of his ability whenever they play one (not Call Friend! itself, nor the cards he plays).
/// </summary>
public class FriendPower : Sts2KirbyTheStarWarriorPower
{
    private bool _isPlaying;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override bool ShouldPlayVfx => false;

    public override Creature ModifyUnblockedDamageTarget(Creature target, decimal amount, ValueProp props, Creature? dealer) =>
        target == Owner.PetOwner?.Creature && Owner.IsAlive && props.IsPoweredAttack() ? Owner : target;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.IsDead || Owner.PetOwner is not { } player || Owner.Monster is not FriendKirby friend) return;
        if (cardPlay.Card.Owner != player || cardPlay.Card is CallFriend) return;
        // Cards that friends play don't make friends play
        if (player.Creature.Pets.Any(p => p.GetPower<FriendPower>()?._isPlaying == true)) return;
        if (Owner.CombatState is not { } combatState || CombatManager.Instance.IsOverOrEnding) return;

        IReadOnlyList<CardModel> cards = Playable(friend.Ability.AllCards());
        if (cards.Count == 0) cards = Playable(friend.Ability.RandomCards(player));
        if (player.RunState.Rng.CombatCardGeneration.NextItem(cards) is not { } canonical) return;

        _isPlaying = true;
        try
        {
            Flash();
            await CreatureCmd.TriggerAnim(Owner, canonical.Type == CardType.Attack ? "Attack" : "Cast", 0.1f);
            // A dupe: gone once played, in none of the piles
            await CardCmd.AutoPlay(choiceContext, combatState.CreateCard(canonical, player).CreateDupe(player), null);
        }
        finally
        {
            _isPlaying = false;
        }
    }

    private static List<CardModel> Playable(IEnumerable<CardModel> cards) =>
        cards.Where(c => !c.CanonicalKeywords.Contains(CardKeyword.Unplayable)).ToList();
}
