using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Multiplayer;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Puts <see cref="PortraitAbilityBadge"/> on the character icons of the multiplayer player list.</summary>
[HarmonyPatch(typeof(NMultiplayerPlayerState), nameof(NMultiplayerPlayerState._Ready))]
public static class MultiplayerPortraitPatch
{
    [HarmonyPostfix]
    public static void Postfix(NMultiplayerPlayerState __instance) =>
        PortraitAbilityBadge.Attach(__instance.GetNode<TextureRect>("%CharacterIcon"), __instance.Player);
}
