using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

public static class KirbyCardTags
{
    /// <summary>The card's attacks are Spitting ones: Air Drop makes them stronger, Landia copies them.</summary>
    [CustomEnum]
    public static CardTag Spitting;

    /// <summary>The card applies Boomerang (<see cref="Abilities.BoomerangCmd"/>).</summary>
    [CustomEnum]
    public static CardTag Boomerang;
}
