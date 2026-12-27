using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;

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

    public static CopyAbility? Ability(Player player) => CopyAbilities.Get(AbilityId[player]);
}
