using MegaCrit.Sts2.Core.Entities.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>The rarity of the cards made for the abilities: it only depends on the slot they replace, whatever the sheet says.</summary>
public static class AbilityRarities
{
    /// <summary>Card ID -> rarity. A card with several slots goes by the first one, in the order of the sheet's rows.</summary>
    private static readonly Dictionary<string, CardRarity> ByCard = CopyAbilities.All.SelectMany(ability => ability.Cards)
        .GroupBy(card => card.Value).ToDictionary(slots => slots.Key, slots => Of(slots.Min(card => card.Key)));

    public static CardRarity Of(AbilitySlot slot) => slot switch
    {
        AbilitySlot.Strike or AbilitySlot.Defend or AbilitySlot.Inhale => CardRarity.Common,
        AbilitySlot.HypernovaInhale => CardRarity.Ancient,
        AbilitySlot.AbilityAttack or AbilitySlot.AbilitySkill or AbilitySlot.AbilityPower => CardRarity.Rare,
        _ => CardRarity.Uncommon,
    };

    /// <summary>Token for a card that no ability has yet.</summary>
    public static CardRarity Of(string cardId) => ByCard.GetValueOrDefault(cardId, CardRarity.Token);
}
