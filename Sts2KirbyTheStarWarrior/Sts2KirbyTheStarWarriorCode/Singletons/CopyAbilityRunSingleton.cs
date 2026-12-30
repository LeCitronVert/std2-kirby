using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Singletons;

/// <summary>What happens around fights: an ability gained since the last one starts, and the one he has at the end is lost for a card reward and its potion.</summary>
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
    /// has none, and the potion that gives the ability back. Added here rather than at the end of the combat because
    /// the game can't save a reward made of a list of cards: this also runs when continuing a run on its rewards.
    /// </summary>
    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (room is not CombatRoom || rewards.Count == 0 || CopyAbilityState.ForReward(player) is not { } ability) return false;

        var roomOptions = CardCreationOptions.ForRoom(player, room.RoomType);
        var cards = PickCards(player, ability, roomOptions.RarityOdds)
            .Select(card => player.RunState.CreateCard(card, player)).ToList();
        rewards.Add(cards.Count > 0
            ? new CardReward(cards, CardCreationSource.Encounter, player, roomOptions)
            : new CardReward(new CardCreationOptions(ability.RandomPools, roomOptions.Source, roomOptions.RarityOdds),
                RewardCards, player));
        if (AbilityStars.Of(ability) is { } star) rewards.Add(new PotionReward(star.ToMutable(), player));
        return true;
    }

    /// <summary>
    /// Different cards of the ability, with the rarity odds of a normal reward of that fight. The rarity is the one of the
    /// slot, also for the characters' cards (some are Basic). Never the Ancient one: that needs Hypernova Inhale.
    /// </summary>
    private static List<CardModel> PickCards(Player player, CopyAbility ability, CardRarityOddsType odds)
    {
        var rng = player.PlayerRng.Rewards;
        var pool = ability.AllCards().Where(c => AbilityRarities.Of(c.Id.Entry) != CardRarity.Ancient).ToList();
        var picked = new List<CardModel>();
        while (picked.Count < RewardCards && pool.Count > 0)
        {
            // The base odds: this reward doesn't use up the bad luck protection of the normal ones
            var rolled = player.PlayerOdds.CardRarity.RollWithBaseOdds(odds, rng);
            var rarity = FallbackOrder(rolled).First(r => pool.Any(c => AbilityRarities.Of(c.Id.Entry) == r));
            var card = rng.NextItem(pool.Where(c => AbilityRarities.Of(c.Id.Entry) == rarity).ToList())!;
            pool.Remove(card);
            picked.Add(card);
        }
        return picked;
    }

    /// <summary>An ability has few cards: when none is left of the rolled rarity, the closest lower one, then the higher ones.</summary>
    private static CardRarity[] FallbackOrder(CardRarity rolled) => rolled switch
    {
        CardRarity.Rare => [CardRarity.Rare, CardRarity.Uncommon, CardRarity.Common],
        CardRarity.Uncommon => [CardRarity.Uncommon, CardRarity.Common, CardRarity.Rare],
        _ => [CardRarity.Common, CardRarity.Uncommon, CardRarity.Rare],
    };
}
