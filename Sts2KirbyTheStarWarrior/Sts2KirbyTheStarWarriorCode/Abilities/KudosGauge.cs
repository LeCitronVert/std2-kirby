using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Cyborg Metal's Kudos, from the Copen and Gunvolt mod: every player has some, but only sees them once they were gifted
/// some. By reflection, since their type is that mod's. Nothing happens without it.
/// </summary>
public static class KudosGauge
{
    private const int Max = 300;

    private static readonly Lazy<Type?> Mod = new(() => CopyAbility.FindCard("STSGUNVOLTCOPEN-NEON_RAY") == null
        ? null : AccessTools.TypeByName("StsGunvoltCopen.StsGunvoltCopenCode.Duo.EpKudos"));

    public static void Open(Player player) => Set(player, true);

    public static void Close(Player player) => Set(player, false);

    private static void Set(Player player, bool isOpen)
    {
        if (Mod.Value is not { } type) return;
        var mod = Traverse.Create(type);
        var state = Traverse.Create(mod.Method("Get", player).GetValue());
        var max = isOpen ? Max : mod.Method("ComputeMaxKudos", player).GetValue<int>();
        state.Field("KudosGifted").SetValue(isOpen);
        state.Field("MaxKudos").SetValue(max);
        state.Field("Kudos").SetValue(Math.Min(state.Field("Kudos").GetValue<int>(), max));
        mod.Method("NotifyChanged", player).GetValue();
    }
}
