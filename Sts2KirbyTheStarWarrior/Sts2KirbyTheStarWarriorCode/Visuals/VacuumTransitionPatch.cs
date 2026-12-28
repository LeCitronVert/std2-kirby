using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Plays the <see cref="VacuumTransition"/> when the local player starts or continues a run as Kirby.</summary>
[HarmonyPatch(typeof(NTransition), nameof(NTransition.FadeOut))]
public static class VacuumTransitionPatch
{
    [HarmonyPrefix]
    public static bool Play(NTransition __instance, string transitionPath, CancellationToken? cancelToken, ref Task __result)
    {
        // There are no transitions at all at the fastest speed
        if (transitionPath != VacuumTransition.MaterialPath || SaveManager.Instance.PrefsSave.FastMode == FastModeType.Instant) return true;
        __result = VacuumTransition.Play(__instance, cancelToken);
        return false;
    }
}
