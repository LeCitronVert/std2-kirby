using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>A Copy Ability: its name, icon, and what Kirby's Ability cards become while he has it.</summary>
/// <param name="id">Saved with the run and used for the name and the icon: don't rename.</param>
/// <param name="basedOn">Ability whose cards are used for the ones this ability doesn't replace itself.</param>
/// <param name="characterId">ID of the playable character this is the ability of.</param>
public class CopyAbility(string id, CopyAbility? basedOn = null, string? characterId = null)
{
    public string Id { get; } = id;
    public string? CharacterId { get; } = characterId;

    /// <summary>
    /// Slot -> ID of the card its cards become (sheet tabs "Copy Ability: (name)"), which can be another mod's. The cards of
    /// a slot without a replacement, or whose mod isn't there, become random ones (<see cref="RandomCards"/>).
    /// </summary>
    public Dictionary<AbilitySlot, string> Cards { get; init; } = [];

    /// <summary>The slots whose cards stay the same.</summary>
    public HashSet<AbilitySlot> Unchanged { get; init; } = [];

    /// <summary>Slot -> upgrades its replacement gets on top of the ones of the card it replaces.</summary>
    public Dictionary<AbilitySlot, int> ExtraUpgrades { get; init; } = [];

    /// <summary>"Beam", without "Ability".</summary>
    public virtual string Name =>
        new LocString("static_hover_tips", $"STS2KIRBYTHESTARWARRIOR-ABILITY_{Id}.title").GetFormattedText();

    public virtual string IconPath => $"abilities/{Id.ToLowerInvariant()}.png".ImagePath();
    public virtual string BigIconPath => $"abilities/big/{Id.ToLowerInvariant()}.png".ImagePath();

    /// <summary>Kirby's animations while he has it (made by tools/build_assets.py).</summary>
    public virtual string BodyPath => $"{MainFile.ResPath}/scenes/bodies/{Id.ToLowerInvariant()}.tres";

    /// <summary>The picture of the card that offers it (<see cref="CopyAbilityChoice"/>).</summary>
    public virtual string CardArtPath => $"abilities/cards/{Id.ToLowerInvariant()}.png".ImagePath();

    /// <summary>The canonical cards that slot's cards can become (one is picked). Empty: none was chosen for it.</summary>
    public virtual IReadOnlyList<CardModel> ReplacementsFor(AbilitySlot slot, Player player)
    {
        if (Cards.TryGetValue(slot, out var id) && FindCard(id) is { } card) return [card];
        return basedOn?.ReplacementsFor(slot, player) ?? [];
    }

    /// <summary>The canonical card with that ID. Null when it's from a mod that isn't there.</summary>
    public static CardModel? FindCard(string id) => ModelDb.GetByIdOrNull<CardModel>(new ModelId("CARD", id));

    /// <summary>The playable character this is the ability of. Null for the enemies' ones (or if its mod is gone).</summary>
    public CharacterModel? Character => ModelDb.AllCharacters.FirstOrDefault(c => c.Id.Entry == CharacterId);

    /// <summary>
    /// Where random cards come from: the character's cards for a character's ability, otherwise every character's and the
    /// colourless ones.
    /// </summary>
    public IReadOnlyList<CardPoolModel> RandomPools =>
        Character is { } character
            ? [character.CardPool]
            : [.. ModelDb.AllCharacterCardPools, ModelDb.CardPool<ColorlessCardPool>()];

    /// <summary>
    /// What an Ability card without a replacement can become: any Common, Uncommon or Rare card of <see cref="RandomPools"/>
    /// (of every character, if these have none). In the same order for every player of a multiplayer game, whatever order
    /// their mods loaded in.
    /// </summary>
    public IReadOnlyList<CardModel> RandomCards(Player player) =>
        RandomCards(player, RandomPools) is { Count: > 0 } cards ? cards : RandomCards(player, ModelDb.AllCharacterCardPools);

    private static List<CardModel> RandomCards(Player player, IEnumerable<CardPoolModel> pools) => pools
        .SelectMany(p => p.GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint))
        .Where(c => c.CanBeGeneratedInCombat
                    && c.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare)
        .Distinct().OrderBy(c => c.Id.Entry, StringComparer.Ordinal).ToList();

    /// <summary>Every card of this ability, for the end of combat reward.</summary>
    public IReadOnlyList<CardModel> AllCards()
    {
        var ids = (basedOn?.Cards ?? []).Where(c => !Cards.ContainsKey(c.Key)).Concat(Cards).Select(c => c.Value);
        return ids.Distinct().Select(FindCard).OfType<CardModel>().ToList();
    }
}
