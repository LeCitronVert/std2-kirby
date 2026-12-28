using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Singletons;

/// <summary>What happens around fights: an ability gained since the last one starts, and the one he has at the end is lost for a card reward.</summary>
public class CopyAbilityRunSingleton() : CustomSingletonModel(HookType.Run)
{
    private const int RewardCards = 3;

    public override async Task BeforeCombatStart()
    {
        foreach (var player in CombatManager.Instance.DebugOnlyGetState()?.Players ?? [])
        {
            await CopyAbilityCmd.Restore(new ThrowingPlayerChoiceContext(), player);
        }
    }

    /// <summary>Before the game saves the run.</summary>
    public override Task AfterCombatEnd(CombatRoom room)
    {
        foreach (var player in room.CombatState.Players) CopyAbilityState.OnFightEnd(player);
        return Task.CompletedTask;
    }

    /// <summary>
    /// The additional card reward, with the ability's cards only, or the ones it takes random cards from when it
    /// has none. Added here rather than at the end of the combat because
    /// the game can't save a reward made of a list of cards: this also runs when continuing a run on its rewards.
    /// </summary>
    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (room is not CombatRoom || rewards.Count == 0 || CopyAbilityState.ForReward(player) is not { } ability) return false;

        var roomOptions = CardCreationOptions.ForRoom(player, room.RoomType);
        var cards = new List<CardModel>();
        var pool = ability.AllCards().ToList();
        while (cards.Count < RewardCards && player.PlayerRng.Rewards.NextItem(pool) is { } card)
        {
            pool.Remove(card);
            cards.Add(player.RunState.CreateCard(card, player));
        }
        rewards.Add(cards.Count > 0
            ? new CardReward(cards, CardCreationSource.Encounter, player, roomOptions)
            : new CardReward(new CardCreationOptions(ability.RandomPools, roomOptions.Source, roomOptions.RarityOdds),
                RewardCards, player));
        return true;
    }
}
