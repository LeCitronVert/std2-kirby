using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>The shop's screen only has 3 places for potions: adds rows of 3 under them.</summary>
[HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
public static class ShopSlotsPatch
{
    private const string SlotPath = "res://scenes/merchant/merchant_potion.tscn";
    private const int Columns = 3;
    private static readonly Vector2 Pitch = new(150f, 115f); // Columns as the game's

    [HarmonyPrefix]
    public static void Prefix(NMerchantInventory __instance, MerchantInventory inventory)
    {
        if (__instance.GetNodeOrNull<Control>("%Potions") is not { } container) return;
        for (var i = container.GetChildCount(); i < inventory.PotionEntries.Count; i++)
        {
            var slot = ResourceLoader.Load<PackedScene>(SlotPath).Instantiate<NMerchantPotion>();
            slot.Position = new Vector2(i % Columns, i / Columns) * Pitch;
            container.AddChild(slot);
        }
    }
}
