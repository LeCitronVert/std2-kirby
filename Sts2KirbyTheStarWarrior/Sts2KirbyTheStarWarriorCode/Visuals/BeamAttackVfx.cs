using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Hyperbeam's beam, for BeAm AtTaCk, without the Defect's sound: the card has its own.</summary>
[HarmonyPatch(typeof(SfxCmd), nameof(SfxCmd.Play), typeof(string), typeof(float))]
public static class BeamAttackVfx
{
    private static bool _isMuted;

    /// <summary>Returns when it hits, with the beam, still there for a while. Null when nothing is shown.</summary>
    public static async Task<Node?> Fire(Creature owner, IReadOnlyList<Creature> enemies)
    {
        if (enemies.Count == 0 || NCombatRoom.Instance is not { } room) return null;
        if (NHyperbeamVfx.Create(owner, enemies[^1]) is not { } beam) return null;
        _isMuted = true; // It plays its sound as soon as it's added
        try
        {
            room.CombatVfxContainer.AddChildSafely(beam);
        }
        finally
        {
            _isMuted = false;
        }
        await Cmd.Wait(NHyperbeamVfx.hyperbeamAnticipationDuration);
        foreach (var enemy in enemies)
            if (NHyperbeamImpactVfx.Create(owner, enemy) is { } impact) room.CombatVfxContainer.AddChildSafely(impact);
        return beam;
    }

    [HarmonyPrefix]
    public static bool Mute() => !_isMuted;
}
