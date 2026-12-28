using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>
/// Kirby's shops sell 3 Ability Stars on top of their potions: 2 of enemies' abilities, 1 of a character's (only of the mods
/// that are there).
/// </summary>
public static class ShopAbilityStars
{
    private static readonly bool[] IsCharacters = [false, false, true];

    public static void AddTo(MerchantInventory inventory)
    {
        // Not Blitz mode's shops, nor the Fake Merchant's
        if (!inventory.Player.IsKirby() || inventory.CharacterCardEntries.Count == 0) return;
        var potions = (List<MerchantPotionEntry>)inventory.PotionEntries;
        foreach (var isCharacters in IsCharacters)
            if (Pick(inventory, isCharacters) is { } star)
                potions.Add(new MerchantPotionEntry(star.ToMutable(), inventory.Player));
    }

    /// <summary>One that the shop doesn't have already, nor of the ability he has. Uses that player's shop random numbers, like the game.</summary>
    public static AbilityStarPotion? Pick(MerchantInventory? inventory, Player player, bool isCharacters)
    {
        var stocked = inventory?.PotionEntries.Select(e => e.Model).OfType<AbilityStarPotion>().Select(s => s.Ability).ToHashSet() ?? [];
        var options = ModelDb.AllPotions.OfType<AbilityStarPotion>()
            .Where(s => s.Ability.CharacterId != null == isCharacters && CopyAbilities.Obtainable.Contains(s.Ability)
                        && !stocked.Contains(s.Ability) && s.Ability.Id != CopyAbilityState.AbilityId[player])
            .OrderBy(s => s.Id.Entry, StringComparer.Ordinal).ToList();
        return player.PlayerRng.Shops.NextItem(options);
    }

    private static AbilityStarPotion? Pick(MerchantInventory inventory, bool isCharacters) =>
        Pick(inventory, inventory.Player, isCharacters);
}
