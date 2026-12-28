using HarmonyLib;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Runs;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// Kirby's jingle when he dies: as he falls in a fight (any Kirby, for every player), and instead of the game over sound for
/// the player who was him, so that they don't play over each other.
/// </summary>
[HarmonyPatch]
public static class DeathJinglePatches
{
    [HarmonyPostfix, HarmonyPatch(typeof(NCreature), nameof(NCreature.StartDeathAnim))]
    public static void Fall(NCreature __instance)
    {
        if (__instance.Entity?.Player?.IsKirby() == true) KirbySounds.PlayDeathJingle();
    }

    /// <summary>Also outside of fights. The game plays this sound after a won run too: it's left alone then.</summary>
    [HarmonyPrefix, HarmonyPatch(typeof(NAudioManager), nameof(NAudioManager.PlayMusic))]
    public static bool GameOver(string music)
    {
        if (music != TmpSfx.gameOver || LocalContext.GetMe(RunManager.Instance.DebugOnlyGetState()) is not { } player) return true;
        if (!player.IsKirby() || player.Creature.IsAlive) return true;
        KirbySounds.PlayDeathJingle();
        return false;
    }
}
