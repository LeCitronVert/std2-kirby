using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// What an ability would do to identical cards of the deck. Picks nothing at random: the run's random numbers are shared
/// by every player, so only <see cref="AbilityCards.ChangeInto"/> may use them.
/// </summary>
/// <param name="Card">One of the deck's cards.</param>
/// <param name="Count">How many the deck has.</param>
/// <param name="Options">The canonical cards it can become (one is picked). Empty: it stays the same.</param>
/// <param name="IsRandom">No replacement was chosen for it: each copy becomes its own random card.</param>
public record AbilityForecast(CardModel Card, int Count, IReadOnlyList<CardModel> Options, bool IsRandom)
{
    public static IReadOnlyList<AbilityForecast> For(Player player, CopyAbility ability)
    {
        var randomCards = new Lazy<IReadOnlyList<CardModel>>(() => ability.RandomCards(player));
        return player.Deck.Cards.Where(c => c.Keywords.Contains(KirbyKeywords.Ability))
            .GroupBy(c => (c.Id, c.CurrentUpgradeLevel))
            .Select(copies =>
            {
                var options = ability.ReplacementsFor(AbilitySlots.Of(copies.First()), player);
                var isRandom = options.Count == 0;
                return new AbilityForecast(copies.First(), copies.Count(),
                    isRandom ? CopyAbility.RandomCardsFor(copies.First(), randomCards.Value) : options, isRandom);
            }).ToList();
    }

    /// <summary>For display only: that option, upgraded like the card it replaces.</summary>
    public CardModel Preview(CardModel option)
    {
        if (Card.CurrentUpgradeLevel == 0) return option;
        var preview = option.ToMutable();
        while (preview.CurrentUpgradeLevel < Card.CurrentUpgradeLevel && preview.IsUpgradable)
        {
            preview.UpgradeInternal();
            preview.FinalizeUpgradeInternal();
        }
        return preview;
    }
}
