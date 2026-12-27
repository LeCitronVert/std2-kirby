using BaseLib.Utils;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// Kirby's game over animation when he dies in an event or at a rest site: the game makes new visuals for its game over
/// screen there, and only plays Spine animations on them. Fights and the shop don't need this.
/// </summary>
[HarmonyPatch(typeof(NGameOverScreen), "MoveCreaturesToDifferentLayerAndDisableUi")]
public static class GameOverFallPatch
{
    [HarmonyPostfix]
    public static void Postfix(Control ____creatureContainer)
    {
        if (NCombatRoom.Instance != null || NMerchantRoom.Instance != null) return;
        foreach (var visuals in ____creatureContainer.GetChildren().OfType<NCreatureVisuals>())
        {
            if (visuals.Body is AnimatedSprite2D { SpriteFrames: { } frames } && frames.ResourcePath.StartsWith(MainFile.ResPath))
                CustomAnimation.PlayCustomAnimation(visuals, "die");
        }
    }
}
