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
    /// Kirby's card type -> the card type it becomes (sheet tabs "Copy Ability: (name)"). Cards without a replacement
    /// become random ones (<see cref="RandomCards"/>).
    /// </summary>
    public Dictionary<Type, Type> Cards { get; init; } = [];

    /// <summary>"Beam", without "Ability".</summary>
    public virtual string Name =>
        new LocString("static_hover_tips", $"STS2KIRBYTHESTARWARRIOR-ABILITY_{Id}.title").GetFormattedText();

    public virtual string IconPath => $"abilities/{Id.ToLowerInvariant()}.png".ImagePath();
    public virtual string BigIconPath => $"abilities/big/{Id.ToLowerInvariant()}.png".ImagePath();

    /// <summary>The canonical cards <paramref name="card"/> can become (one is picked). Empty: none was chosen for it.</summary>
    public virtual IReadOnlyList<CardModel> ReplacementsFor(CardModel card)
    {
        if (Cards.TryGetValue(card.GetType(), out var type)) return [ModelDb.GetById<CardModel>(ModelDb.GetId(type))];
        return basedOn?.ReplacementsFor(card) ?? [];
    }

    /// <summary>
    /// Where random cards come from: the character's cards for a character's ability, otherwise every character's and the
    /// colourless ones.
    /// </summary>
    public IReadOnlyList<CardPoolModel> RandomPools =>
        ModelDb.AllCharacters.FirstOrDefault(c => c.Id.Entry == CharacterId) is { } character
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

    /// <summary>Every card of this ability, for the end of combat reward.</summary>
    public IReadOnlyList<CardModel> AllCards()
    {
        var types = (basedOn?.Cards ?? []).Where(c => !Cards.ContainsKey(c.Key)).Concat(Cards).Select(c => c.Value);
        return types.Distinct().Select(t => ModelDb.GetById<CardModel>(ModelDb.GetId(t))).ToList();
    }
}
