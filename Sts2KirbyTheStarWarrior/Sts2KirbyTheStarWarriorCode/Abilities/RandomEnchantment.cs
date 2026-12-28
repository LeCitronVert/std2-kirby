using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Blitz;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

public static class RandomEnchantment
{
    /// <summary>
    /// One of the enchantments the game itself gives at random (Blitz mode's shops), with its amount there, among the ones
    /// the card can have. Uses the run's shared random numbers.
    /// </summary>
    public static void Apply(CardModel card, Player player)
    {
        var options = BlitzRunModel.shopEnchantmentOptions.Where(o => o.Item1.CanEnchant(card)).ToList();
        if (options.Count == 0) return;
        var (enchantment, amount) = player.RunState.Rng.CombatCardGeneration.NextItem(options);
        CardCmd.Enchant(enchantment.ToMutable(), card, amount);
    }
}
