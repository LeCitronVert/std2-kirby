using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Puts <see cref="OuchCounter"/> on the energy counter: it slides in and out with it.</summary>
[HarmonyPatch(typeof(NEnergyCounter), nameof(NEnergyCounter.Create))]
public static class OuchCounterPatch
{
    [HarmonyPostfix]
    public static void Postfix(NEnergyCounter? __result, Player player)
    {
        if (__result != null) OuchCounter.Attach(__result, player);
    }
}
