using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Attaches <see cref="AbilityIcon"/> to every creature of a fight.</summary>
[HarmonyPatch(typeof(NCreature), nameof(NCreature._Ready))]
public static class AbilityIconPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCreature __instance)
    {
        if (NCombatRoom.Instance != null) AbilityIcon.Attach(__instance);
    }
}
