using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// With Dragon Sword, Kirby has a Shapeshift Gauge of 50% in the Euden mod, filled the way that mod does for characters
/// without its relics. Patched by name once every mod is loaded, for it not to be a hard dependency.
/// </summary>
[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.InitIds))]
public static class DragonGaugePatches
{
    private const string Mod = "EudenThePrince.EudenThePrinceCode.";
    private const int Capacity = 50;

    private static Type? _dragon;
    private static Type? _relic;
    private static bool _isDone;

    public static bool HasOwnDragon(Player player) => player.Deck.Cards.Any(c => _dragon?.IsInstanceOfType(c) == true);

    [HarmonyPostfix]
    private static void PatchEudenMod()
    {
        if (_isDone || CopyAbility.FindCard("EUDENTHEPRINCE-MIDGARDSORMR") == null) return;
        _isDone = true;
        _dragon = AccessTools.TypeByName(Mod + "Dragons.DragonCard");
        _relic = AccessTools.TypeByName(Mod + "Relics.DragonEnergyRelic");
        var harmony = new Harmony(MainFile.ModId);
        Patch(harmony, Mod + "Dragons.Shapeshifting", "BaseCapacity", nameof(LimitCapacity));
        Patch(harmony, Mod + "Wyrmprints.Shareshifting", "HasEventCard", nameof(AllowEnergy));
    }

    private static void Patch(Harmony harmony, string type, string method, string postfix)
    {
        if (AccessTools.TypeByName(type) is { } target && AccessTools.DeclaredMethod(target, method, [typeof(Player)]) is { } original)
            harmony.Patch(original, postfix: new HarmonyMethod(typeof(DragonGaugePatches), postfix));
        else MainFile.Logger.Error($"Dragon Sword's gauge: {type}.{method} isn't in the Euden mod any more");
    }

    private static void LimitCapacity(Player __0, ref int __result)
    {
        if (!AbilityGauges.Has(__0, CopyAbilities.DragonSword)) return;
        // A gauge of his own is never made smaller
        if (HasOwnDragon(__0) || __0.Relics.Any(r => _relic?.IsInstanceOfType(r) == true))
        {
            __result = Math.Max(__result, Capacity);
            return;
        }
        // The Euden mod gives a whole one to whoever has a Dragon, or is one, unless other players share theirs
        var hasWholeGauge = EudenInterop.SharedGauge(__0) == 0 && (EudenInterop.DragonPile(__0) is { IsEmpty: false }
            || __0.Creature.Powers.Any(p => p.Id.Entry == "EUDENTHEPRINCE-SHAPESHIFTED_POWER"));
        __result += hasWholeGauge ? Capacity - 100 : Capacity;
    }

    /// <summary>Dragon Energy for each hit dealt or taken and each death, as for the characters who got a Dragon from that mod's event.</summary>
    private static void AllowEnergy(Player __0, ref bool __result) => __result |= AbilityGauges.Has(__0, CopyAbilities.DragonSword);
}
