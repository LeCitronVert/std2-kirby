using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Attaches <see cref="AbilityIcon"/> and <see cref="BombList"/> to every creature of a fight, and <see cref="KirbyBody"/> to the Kirbys.</summary>
[HarmonyPatch(typeof(NCreature), nameof(NCreature._Ready))]
public static class AbilityIconPatch
{
    [HarmonyPostfix]
    public static void Postfix(NCreature __instance)
    {
        KirbyBody.Attach(__instance);
        if (NCombatRoom.Instance == null) return;
        AbilityIcon.Attach(__instance);
        BombList.Attach(__instance);
    }
}
