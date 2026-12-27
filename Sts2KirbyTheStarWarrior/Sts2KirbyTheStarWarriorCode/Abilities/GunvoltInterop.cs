using System.Runtime.CompilerServices;
using BaseLib.Utils.ModInterop;
using MegaCrit.Sts2.Core.Entities.Players;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Link to the Copen and Gunvolt mod, without a hard dependency: BaseLib replaces the body when that mod is loaded.
/// </summary>
[ModInterop("StsGunvoltCopen", "StsGunvoltCopen.StsGunvoltCopenCode.Visuals.StrifeFinaleInterop")]
public static class GunvoltInterop
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static bool IsGunvoltTaggedIn(Player player) => false;
}
