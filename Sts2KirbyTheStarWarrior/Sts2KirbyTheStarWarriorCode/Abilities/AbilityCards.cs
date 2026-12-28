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
/// Changes Kirby's Ability cards into the ability's cards, and back, with their upgrades and enchantments. Only the combat's copies change, never the deck.
/// A card that is being played is left alone (the game doesn't expect it to change).
/// </summary>
public static class AbilityCards
{
    /// <summary>On a changed card: a copy of the Ability card it was, to change back into.</summary>
    private static readonly SpireField<CardModel, CardModel?> Original = new(() => null);

    /// <summary>On a changed card: its upgrades that only come from the ability (<see cref="CopyAbility.ExtraUpgrades"/>).</summary>
    private static readonly SpireField<CardModel, int> ExtraUpgrades = new(() => 0);

    /// <summary>On a card that Friend of Darkness made.</summary>
    private static readonly SpireField<CardModel, bool> IsRandomised = new(() => false);

    /// <summary>The <see cref="WaitingAbilityCard"/>s that are out of the fight until Kirby gets an ability.</summary>
    private static readonly SpireField<PlayerCombatState, List<CardModel>> Waiting = new(() => []);

    /// <summary>With Power Combo, only half of the cards, at random, whatever they are now.</summary>
    public static async Task ChangeInto(Player player, CopyAbility ability)
    {
        if (player.PlayerCombatState is not { } combat) return;
        var rng = player.RunState.Rng.CombatCardGeneration; // Shared: same cards for every player
        var waiting = Waiting[combat]!;
        var cards = Changeable(player).Where(c => Original[c] != null || c.Keywords.Contains(KirbyKeywords.Ability))
            .Concat(waiting).Where(c => !ability.Unchanged.Contains(AbilitySlots.Of(Original[c] ?? c))).ToList();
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
            canonical ??= rng.NextItem(randomCards ??= ability.RandomCards(player));
            if (canonical == null) continue;

            var replacement = card.CardScope!.CreateCard(canonical, player);
            var level = Math.Max(OwnLevel(card), current.CurrentUpgradeLevel);
            var extra = picked[slot] != null ? ability.ExtraUpgrades.GetValueOrDefault(slot) : 0;
            UpgradeTo(replacement, level + extra);
            EnchantmentCopy.Apply(card, replacement);
            EnchantmentCopy.Apply(current, replacement); // If the last ability's card couldn't have it
            ExtraUpgrades[replacement] = Math.Clamp(replacement.CurrentUpgradeLevel - level, 0, extra);
            if (waiting.Remove(card))
            {
                Original[replacement] = card;
                arrivals.Add((replacement, card.IsUpgraded ? PileType.Draw : PileType.Discard));
                continue;
            }
            if (Original[card] is { } original)
            {
                UpgradeTo(original, level);
                EnchantmentCopy.Apply(card, original);
            }
            else original = Copy(card);
            Original[card] = null;
            Original[replacement] = original;
            changes.Add(new CardTransformation(card, replacement));
        }
        await CardCmd.Transform(changes, null, CardPreviewStyle.None);
        foreach (var (card, pile) in arrivals)
            await CardPileCmd.AddGeneratedCardToCombat(card, pile, player, CardPilePosition.Random);
        await AbilityGauges.Update(player);
    }

    /// <summary>Whether a Copy Ability made that card out of one of his.</summary>
    public static bool IsFromAbility(CardModel card) => Original[card] != null || IsRandomised[card];

    /// <summary>Friend of Darkness: changes the card, for the rest of the fight, into one of a random ability's, enchanted. Keeps its upgrades.</summary>
    public static async Task Randomise(CardModel card)
    {
        var player = card.Owner;
        var rng = player.RunState.Rng.CombatCardGeneration; // Shared: same card for every player
        if (rng.NextItem(CopyAbilities.Obtainable) is not { } ability) return;
        var options = ability.AllCards().Where(c => c.Id != card.Id).ToList();
        if (options.Count == 0) options = ability.RandomCards(player).Where(c => c.Id != card.Id).ToList();
        if (rng.NextItem(options) is not { } canonical) return;

        var replacement = card.CardScope!.CreateCard(canonical, player);
        UpgradeTo(replacement, OwnLevel(card));
        RandomEnchantment.Apply(replacement, player);
        IsRandomised[replacement] = true;
        await CardCmd.Transform([new CardTransformation(card, replacement)], null, CardPreviewStyle.None);
    }

    /// <summary>Whether one of his cards in this fight was that kind of Ability card before the ability changed it.</summary>
    public static bool HasChanged(Player player, AbilitySlot slot) =>
        player.PlayerCombatState?.AllCards.Any(c => Original[c] is { } original && AbilitySlots.Of(original) == slot) ?? false;

    /// <summary>
    /// A card that was being played when the ability was lost was left alone: changes it back once it reaches its pile.
    /// </summary>
    public static async Task ChangeBackAfterPlay(CardModel card)
    {
        if (Original[card] != null && CopyAbilityState.Ability(card.Owner) == null) await ChangeBack(card.Owner);
    }

    /// <summary>Upgrades and enchantments gained in the meantime are kept.</summary>
    public static async Task ChangeBack(Player player)
    {
        var changes = new List<CardTransformation>();
        var leaving = new List<CardModel>();
        foreach (var card in Changeable(player))
        {
            if (Original[card] is not { } original) continue;
            Original[card] = null;
            UpgradeTo(original, OwnLevel(card));
            EnchantmentCopy.Apply(card, original);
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

    /// <summary>Without the upgrades that only come from the ability.</summary>
    private static int OwnLevel(CardModel card) => card.CurrentUpgradeLevel - ExtraUpgrades[card];

    private static void UpgradeTo(CardModel card, int level)
    {
        while (card.CurrentUpgradeLevel < level && card.IsUpgradable) CardCmd.Upgrade(card, CardPreviewStyle.None);
    }
}
