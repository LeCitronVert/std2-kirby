using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.sts2.Core.Nodes.TopBar;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Puts <see cref="PortraitAbilityBadge"/> on the top bar's character icon.</summary>
[HarmonyPatch(typeof(NTopBarPortrait), nameof(NTopBarPortrait.Initialize))]
public static class TopBarPortraitPatch
{
    [HarmonyPostfix]
    public static void Postfix(NTopBarPortrait __instance, Player player) => PortraitAbilityBadge.Attach(__instance, player);
}
