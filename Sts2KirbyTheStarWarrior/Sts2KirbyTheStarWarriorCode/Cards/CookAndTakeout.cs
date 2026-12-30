using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Cook's: <see cref="CookingCard"/>, and gives every player a <see cref="Leftovers"/> with as much Block as the heal.</summary>
public class CookAndTakeout : CookingCard
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [..base.ExtraHoverTips, HoverTipFactory.FromPotion<Leftovers>()];

    protected override async Task AfterCooked(int heal)
    {
        foreach (var player in Owner.RunState.Players.Where(p => p.Creature.IsAlive).ToList())
        {
            var leftovers = (Leftovers)ModelDb.Potion<Leftovers>().ToMutable();
            leftovers.Block = heal;
            await PotionCmd.TryToProcure(leftovers, player);
        }
    }
}
