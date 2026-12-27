using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// The ability of a character that has none of its own (other mods): the Ability cards become cards of that character
/// (sheet tab "Copy Ability: Other characters (automatic)").
/// </summary>
public class AutomaticAbility(CharacterModel character) : CopyAbility(IdPrefix + character.Id.Entry, characterId: character.Id.Entry)
{
    private const string IdPrefix = "AUTO:";

    private static readonly Dictionary<string, AutomaticAbility> Cache = [];

    public override string Name => character.Title.GetFormattedText();
    public override string IconPath => CopyAbilities.Copy.IconPath;
    public override string BigIconPath => CopyAbilities.Copy.BigIconPath;
    public override string CardArtPath => CopyAbilities.Copy.CardArtPath;
    public override string BodyPath => CopyAbilities.Copy.BodyPath;

    public static AutomaticAbility For(CharacterModel character)
    {
        var id = IdPrefix + character.Id.Entry;
        if (!Cache.TryGetValue(id, out var ability)) Cache[id] = ability = new AutomaticAbility(character);
        return ability;
    }

    public static AutomaticAbility? Get(string id) =>
        ModelDb.AllCharacters.FirstOrDefault(c => IdPrefix + c.Id.Entry == id) is { } character ? For(character) : null;

    public override IReadOnlyList<CardModel> ReplacementsFor(AbilitySlot slot, Player player)
    {
        // By priority: the first rule that finds cards wins
        Func<CardModel, bool>[] rules = slot switch
        {
            AbilitySlot.Strike => Rules(CardTag.Strike, CardType.Attack),
            AbilitySlot.Defend => Rules(CardTag.Defend, CardType.Skill),
            AbilitySlot.Inhale =>
            [
                c => IsBasic(c) && !c.Tags.Contains(CardTag.Strike) && !c.Tags.Contains(CardTag.Defend),
                c => Costs(c, 0) && c.Type == CardType.Skill,
                c => Costs(c, 0),
                _ => true,
            ],
            _ => [],
        };
        var pool = character.CardPool.GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
            .Where(c => c.Rarity is CardRarity.Basic or CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare)
            .ToList();
        return rules.Select(rule => pool.Where(rule).ToList()).FirstOrDefault(cards => cards.Count > 0) ?? [];
    }

    private static Func<CardModel, bool>[] Rules(CardTag tag, CardType type) =>
    [
        c => c.Tags.Contains(tag) && !IsBasic(c) && Costs(c, 1),
        c => c.Tags.Contains(tag) && !IsBasic(c),
        c => c.Type == type && !IsBasic(c) && Costs(c, 1),
        c => c.Tags.Contains(tag),
    ];

    private static bool IsBasic(CardModel card) => card.Rarity == CardRarity.Basic;

    private static bool Costs(CardModel card, int cost) => !card.EnergyCost.CostsX && card.EnergyCost.Canonical == cost;
}
