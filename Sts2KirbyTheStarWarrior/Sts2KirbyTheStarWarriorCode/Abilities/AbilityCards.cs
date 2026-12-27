using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Changes Kirby's Ability cards into the ability's cards, and back. Only the combat's copies change, never the deck.
/// A card that is being played is left alone (the game doesn't expect it to change).
/// </summary>
public static class AbilityCards
{
    /// <summary>On a changed card: a copy of the Ability card it was, to change back into.</summary>
    private static readonly SpireField<CardModel, CardModel?> Original = new(() => null);

    public static async Task ChangeInto(Player player, CopyAbility ability)
    {
        var changes = new List<CardTransformation>();
        var rng = player.RunState.Rng.CombatCardGeneration; // Shared: same cards for every player
        var picked = new Dictionary<Type, CardModel?>();
        IReadOnlyList<CardModel>? randomCards = null;
        foreach (var card in Changeable(player).Where(c => c.Keywords.Contains(KirbyKeywords.Ability)))
        {
            // Every copy of a card becomes the same replacement. Without one, each copy becomes its own random card.
            if (!picked.TryGetValue(card.GetType(), out var canonical))
            {
                var options = ability.ReplacementsFor(card);
                canonical = options.Count > 1 ? rng.NextItem(options) : options.FirstOrDefault();
                picked[card.GetType()] = canonical;
            }
            canonical ??= rng.NextItem(randomCards ??= ability.RandomCards(player));
            if (canonical == null) continue;

            var original = card.CreateClone();
            original.DeckVersion = card.DeckVersion;
            var replacement = card.CardScope!.CreateCard(canonical, player);
            UpgradeTo(replacement, card.CurrentUpgradeLevel);
            Original[replacement] = original;
            changes.Add(new CardTransformation(card, replacement));
        }
        await CardCmd.Transform(changes, null, CardPreviewStyle.None);
    }

    /// <summary>Upgrades gained in the meantime are kept.</summary>
    public static async Task ChangeBack(Player player)
    {
        var changes = new List<CardTransformation>();
        foreach (var card in Changeable(player))
        {
            if (Original[card] is not { } original) continue;
            Original[card] = null;
            UpgradeTo(original, card.CurrentUpgradeLevel);
            changes.Add(new CardTransformation(card, original));
        }
        await CardCmd.Transform(changes, null, CardPreviewStyle.None);
    }

    private static List<CardModel> Changeable(Player player) =>
        player.PlayerCombatState?.AllCards.Where(c => c.Pile?.Type != PileType.Play).ToList() ?? [];

    private static void UpgradeTo(CardModel card, int level)
    {
        while (card.CurrentUpgradeLevel < level && card.IsUpgradable) CardCmd.Upgrade(card, CardPreviewStyle.None);
    }
}
