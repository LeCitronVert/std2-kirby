using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Saves;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>When something refills the shop (The Courier), an Ability Star is replaced by another one of the same kind.</summary>
[HarmonyPatch(typeof(MerchantPotionEntry), "RestockAfterPurchase")]
public static class ShopRestockPatch
{
    [HarmonyPrefix]
    public static bool Prefix(MerchantPotionEntry __instance, MerchantInventory? inventory)
    {
        if (__instance.Model is not AbilityStarPotion sold) return true;
        if (ShopAbilityStars.Pick(inventory, __instance.Player, sold.Ability.CharacterId != null) is not { } star) return true;
        AccessTools.PropertySetter(typeof(MerchantPotionEntry), nameof(MerchantPotionEntry.Model))
            .Invoke(__instance, [star.ToMutable()]);
        __instance.CalcCost();
        SaveManager.Instance.MarkPotionAsSeen(star);
        return false;
    }
}
