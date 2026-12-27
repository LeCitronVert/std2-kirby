using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Kirby's ability and Ouch! count, saved with the run: they carry over between fights. In combat, the powers show them
/// (<see cref="Powers.CopyAbilityPower"/>, <see cref="Powers.OuchPower"/>) and keep them up to date.
/// </summary>
public static class CopyAbilityState
{
    /// <summary>How many Ouch! make Kirby lose his ability.</summary>
    public const int MaxOuch = 3;

    /// <summary>The ability's ID, empty for none.</summary>
    public static readonly SavedSpireField<Player, string> AbilityId = new(() => "", "KirbyCopyAbility");

    public static readonly SavedSpireField<Player, int> Ouch = new(() => 0, "KirbyOuch");

    /// <summary>The ability he has right now: Wheelie Rider takes the place of the saved one while he rides.</summary>
    public static CopyAbility? Ability(Player player) => IsRiding(player) ? CopyAbilities.WheelieRider : Saved(player);

    /// <summary>The ability that carries over between fights.</summary>
    public static CopyAbility? Saved(Player player) => CopyAbilities.Get(AbilityId[player]);

    /// <summary>On Wheelie Rider: the saved ability and Ouch! are left as they were, to come back afterwards.</summary>
    public static bool IsRiding(Player player) => player.Creature.HasPower<WheelieRiderPower>();
}
