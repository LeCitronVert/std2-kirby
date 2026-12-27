using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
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
    /// Slot -> the card type its cards become (sheet tabs "Copy Ability: (name)"). The cards of a slot without a
    /// replacement become random ones (<see cref="RandomCards"/>).
    /// </summary>
    public Dictionary<AbilitySlot, Type> Cards { get; init; } = [];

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
        if (Cards.TryGetValue(slot, out var type)) return [ModelDb.GetById<CardModel>(ModelDb.GetId(type))];
        return basedOn?.ReplacementsFor(slot, player) ?? [];
    }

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
    /// What an Ability card without a replacement can become: Common, Uncommon and Rare cards of <see cref="RandomPools"/>.
    /// In the same order for every player of a multiplayer game, whatever order their mods loaded in.
    /// </summary>
    public IReadOnlyList<CardModel> RandomCards(Player player) => RandomPools
        .SelectMany(p => p.GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint))
        .Where(c => c.CanBeGeneratedInCombat
                    && c.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare)
        .Distinct().OrderBy(c => c.Id.Entry, StringComparer.Ordinal).ToList();

    /// <summary>Which of <see cref="RandomCards"/> that Ability card can become.</summary>
    public static IReadOnlyList<CardModel> RandomCardsFor(CardModel card, IReadOnlyList<CardModel> randomCards) =>
        card is WaitingAbilityCard waiting ? waiting.Among(randomCards) : randomCards;

    /// <summary>Every card of this ability, for the end of combat reward.</summary>
    public IReadOnlyList<CardModel> AllCards()
    {
        var types = (basedOn?.Cards ?? []).Where(c => !Cards.ContainsKey(c.Key)).Concat(Cards).Select(c => c.Value);
        return types.Distinct().Select(t => ModelDb.GetById<CardModel>(ModelDb.GetId(t))).ToList();
    }
}
