using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

public static class EnchantmentCopy
{
    /// <summary>
    /// Copies the enchantment and its state (used up, damage gained...). Nothing happens if the other card can't have it,
    /// or already has a different one.
    /// </summary>
    public static void Apply(CardModel from, CardModel to)
    {
        if (from.Enchantment is not { } enchantment) return;
        var copy = (EnchantmentModel)enchantment.MutableClone();
        if (to.Enchantment is { } current)
        {
            if (current.GetType() != copy.GetType()) return;
            // Only its state is new: what it changed on the card is already done
            to.ClearEnchantmentInternal();
            to.EnchantInternal(copy, copy.Amount);
        }
        else if (copy.CanEnchant(to)) CardCmd.Enchant(copy, to, copy.Amount);
    }
}
