using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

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
        var pool = character.CardPool.GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint).ToList();
        // By priority: the first rule that finds cards wins. None does: any card (CopyAbility.RandomCards)
        IEnumerable<CardModel>[] rules = slot switch
        {
            AbilitySlot.Strike => Rules(pool, CardTag.Strike, CardType.Attack),
            AbilitySlot.Defend => Rules(pool, CardTag.Defend, CardType.Skill),
            AbilitySlot.Inhale =>
            [
                pool.Where(c => IsBasic(c) && !c.Tags.Contains(CardTag.Strike) && !c.Tags.Contains(CardTag.Defend)),
                Playable(pool).Where(c => Costs(c, 0) && c.Type == CardType.Skill),
                Playable(pool).Where(c => Costs(c, 0)),
            ],
            AbilitySlot.HypernovaInhale =>
            [
                // What Archaic Tooth turns their starter card into
                Ancients(character.StartingDeck.OfType<ITranscendenceCard>().Select(c => c.GetTranscendenceTransformedCard())),
                Ancients(pool),
                Ancients(ModelDb.CardPool<EventCardPool>().AllCards),
                Ancients(ModelDb.AllCharacterCardPools.SelectMany(p => p.AllCards))
                    .Where(c => c is not (HypernovaInhale or AbilityReplacementCard)),
            ],
            AbilitySlot.AbilityAttack => [Always(pool, CardType.Attack, CardRarity.Rare)],
            AbilitySlot.AbilitySkill => [Always(pool, CardType.Skill, CardRarity.Rare)],
            AbilitySlot.AbilityPower => [Always(pool, CardType.Power, CardRarity.Rare)],
            AbilitySlot.OtherAttack => [Always(pool, CardType.Attack, CardRarity.Uncommon)],
            AbilitySlot.OtherSkill => [Always(pool, CardType.Skill, CardRarity.Uncommon)],
            AbilitySlot.OtherPower => [Always(pool, CardType.Power, CardRarity.Uncommon)],
            _ => [],
        };
        // In the same order for every player, whatever order their mods loaded in
        return rules.Select(rule => rule.Distinct().OrderBy(c => c.Id.Entry, StringComparer.Ordinal).ToList())
            .FirstOrDefault(cards => cards.Count > 0) ?? [];
    }

    private static IEnumerable<CardModel>[] Rules(List<CardModel> pool, CardTag tag, CardType type) =>
    [
        Playable(pool).Where(c => c.Tags.Contains(tag) && Costs(c, 1)),
        Playable(pool).Where(c => c.Tags.Contains(tag)),
        Playable(pool).Where(c => c.Type == type && Costs(c, 1)),
        pool.Where(c => c.Tags.Contains(tag) && IsBasic(c)),
    ];

    /// <summary>
    /// Always the same card of that type and rarity: the first by ID. For Powers, the first of those with the fewest things
    /// that only their mod has.
    /// </summary>
    private static IEnumerable<CardModel> Always(List<CardModel> pool, CardType type, CardRarity rarity) => Playable(pool)
        .Where(c => c.Type == type && c.Rarity == rarity)
        .OrderBy(c => type == CardType.Power ? ModContent.CountIn(c) : 0).ThenBy(c => c.Id.Entry, StringComparer.Ordinal).Take(1);

    private static IEnumerable<CardModel> Playable(IEnumerable<CardModel> cards) => cards.Where(c =>
        c.CanBeGeneratedInCombat && c.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare);

    private static IEnumerable<CardModel> Ancients(IEnumerable<CardModel> cards) => cards.Where(c => c.Rarity == CardRarity.Ancient);

    private static bool IsBasic(CardModel card) => card.Rarity == CardRarity.Basic;

    private static bool Costs(CardModel card, int cost) => !card.EnergyCost.CostsX && card.EnergyCost.Canonical == cost;
}
