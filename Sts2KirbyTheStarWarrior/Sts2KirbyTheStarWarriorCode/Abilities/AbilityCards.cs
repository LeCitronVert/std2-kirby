using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Random;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Changes Kirby's Ability cards into the ability's cards, and back. Only the combat's copies change, never the deck.
/// A card that is being played is left alone (the game doesn't expect it to change).
/// </summary>
public static class AbilityCards
{
    /// <summary>On a changed card: a copy of the Ability card it was, to change back into.</summary>
    private static readonly SpireField<CardModel, CardModel?> Original = new(() => null);

    /// <summary>The <see cref="WaitingAbilityCard"/>s that are out of the fight until Kirby gets an ability.</summary>
    private static readonly SpireField<PlayerCombatState, List<CardModel>> Waiting = new(() => []);

    /// <summary>With Power Combo, only half of the cards, at random, whatever they are now.</summary>
    public static async Task ChangeInto(Player player, CopyAbility ability)
    {
        if (player.PlayerCombatState is not { } combat) return;
        var rng = player.RunState.Rng.CombatCardGeneration; // Shared: same cards for every player
        var waiting = Waiting[combat]!;
        var cards = Changeable(player).Where(c => Original[c] != null || c.Keywords.Contains(KirbyKeywords.Ability))
            .Concat(waiting).ToList();
        if (player.Creature.HasPower<PowerComboPower>()) cards = PickHalf(cards, rng);

        var changes = new List<CardTransformation>();
        var arrivals = new List<(CardModel Card, PileType Pile)>();
        var picked = new Dictionary<AbilitySlot, CardModel?>();
        IReadOnlyList<CardModel>? randomCards = null;
        foreach (var card in cards)
        {
            var current = Original[card] ?? card;
            var slot = AbilitySlots.Of(current);
            // Every card of a slot becomes the same replacement. Without one, each copy becomes its own random card.
            if (!picked.TryGetValue(slot, out var canonical))
            {
                var options = ability.ReplacementsFor(slot, player);
                canonical = options.Count > 1 ? rng.NextItem(options) : options.FirstOrDefault();
                picked[slot] = canonical;
            }
            canonical ??= rng.NextItem(CopyAbility.RandomCardsFor(current, randomCards ??= ability.RandomCards(player)));
            if (canonical == null) continue;

            var replacement = card.CardScope!.CreateCard(canonical, player);
            UpgradeTo(replacement, card.CurrentUpgradeLevel);
            if (waiting.Remove(card))
            {
                Original[replacement] = card;
                arrivals.Add((replacement, card.IsUpgraded ? PileType.Draw : PileType.Discard));
                continue;
            }
            if (Original[card] is { } original) UpgradeTo(original, card.CurrentUpgradeLevel);
            else original = Copy(card);
            Original[card] = null;
            Original[replacement] = original;
            changes.Add(new CardTransformation(card, replacement));
        }
        await CardCmd.Transform(changes, null, CardPreviewStyle.None);
        foreach (var (card, pile) in arrivals)
            await CardPileCmd.AddGeneratedCardToCombat(card, pile, player, CardPilePosition.Random);
    }

    /// <summary>Upgrades gained in the meantime are kept.</summary>
    public static async Task ChangeBack(Player player)
    {
        var changes = new List<CardTransformation>();
        var leaving = new List<CardModel>();
        foreach (var card in Changeable(player))
        {
            if (Original[card] is not { } original) continue;
            Original[card] = null;
            UpgradeTo(original, card.CurrentUpgradeLevel);
            if (original is WaitingAbilityCard)
            {
                Waiting[player.PlayerCombatState!]!.Add(original);
                leaving.Add(card);
            }
            else if (original is InhaledEnemyCard { HoldsAnEnemy: false }) leaving.Add(card); // Its enemies got out meanwhile
            else changes.Add(new CardTransformation(card, original));
        }
        await CardCmd.Transform(changes, null, CardPreviewStyle.None);
        await CardPileCmd.RemoveFromCombat(leaving);
    }

    /// <summary>Start of a fight without an ability.</summary>
    public static async Task SitOut(Player player)
    {
        var cards = Changeable(player).Where(c => c is WaitingAbilityCard).ToList();
        if (cards.Count == 0) return;
        Waiting[player.PlayerCombatState!]!.AddRange(cards.Select(Copy));
        await CardPileCmd.RemoveFromCombat(cards, skipVisuals: true);
    }

    private static List<CardModel> Changeable(Player player) =>
        player.PlayerCombatState?.AllCards.Where(c => c.Pile?.Type != PileType.Play).ToList() ?? [];

    /// <summary>Rounded up, in their original order.</summary>
    private static List<CardModel> PickHalf(List<CardModel> cards, Rng rng)
    {
        var half = (cards.Count + 1) / 2;
        var left = cards.ToList();
        while (left.Count > cards.Count - half) left.RemoveAt(rng.NextInt(left.Count));
        return cards.Except(left).ToList();
    }

    private static CardModel Copy(CardModel card)
    {
        var copy = card.CreateClone();
        copy.DeckVersion = card.DeckVersion;
        return copy;
    }

    private static void UpgradeTo(CardModel card, int level)
    {
        while (card.CurrentUpgradeLevel < level && card.IsUpgradable) CardCmd.Upgrade(card, CardPreviewStyle.None);
    }
}
