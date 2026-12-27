using System.Runtime.CompilerServices;
using BaseLib.Utils.ModInterop;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Link to the Euden mod, without a hard dependency: BaseLib replaces the bodies when that mod is loaded.
/// </summary>
[ModInterop("EudenThePrince")]
public static class EudenInterop
{
    /// <summary>Where the player's Dragons are during a fight.</summary>
    [InteropTarget("EudenThePrince.EudenThePrinceCode.Dragons.DragonPile", "For")]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static CardPile? DragonPile(Player player) => null;

    /// <summary>The size of the gauge the other players share with them, in %.</summary>
    [InteropTarget("EudenThePrince.EudenThePrinceCode.Wyrmprints.Shareshifting", "SharedGauge")]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int SharedGauge(Player player) => 0;
}
