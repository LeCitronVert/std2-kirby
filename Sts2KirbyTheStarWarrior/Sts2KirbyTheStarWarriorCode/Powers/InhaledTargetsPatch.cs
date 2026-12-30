using HarmonyLib;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>
/// Attacks on all or random enemies leave out the inhaled ones: the game only leaves out the dead, whatever ShouldAllowHitting says.
/// Inhaled players can still be hit (see <see cref="InhaledPower"/>).
/// </summary>
[HarmonyPatch(typeof(AttackCommand), "GetPossibleTargets")]
public static class InhaledTargetsPatch
{
    [HarmonyPostfix]
    public static void Postfix(AttackCommand __instance, ref IReadOnlyList<Creature> __result)
    {
        if (__instance.IsSingleTargeted) return;
        __result = __result.Where(c => c.IsPlayer || !c.HasPower<InhaledPower>()).ToList();
    }
}
