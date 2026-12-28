using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>Before the shop numbers what it sells.</summary>
[HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.Setup))]
public static class ShopStockPatch
{
    [HarmonyPrefix]
    public static void Prefix(MerchantInventory __instance) => ShopAbilityStars.AddTo(__instance);
}
