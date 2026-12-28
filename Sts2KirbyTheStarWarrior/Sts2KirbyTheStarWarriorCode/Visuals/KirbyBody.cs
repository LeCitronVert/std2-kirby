using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Friends;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// Kirby's sprites in a fight: the ones of the ability he has, puffed up with an enemy or an ally in his mouth. Visual only, polled,
/// so that it's right however the ability or the enemy went away.
/// </summary>
public static class KirbyBody
{
    private static readonly string PlainPath = $"{MainFile.ResPath}/scenes/bodies/kirby.tres";

    public static void Attach(NCreature node)
    {
        if (node.Entity.Monster is FriendKirby friend && node.Body is AnimatedSprite2D friendSprite)
            FriendColors.Dress(friendSprite, friend);
        if (node.Entity.Player is not { } player || !player.IsKirby() || node.Body is not AnimatedSprite2D sprite) return;

        var shownPath = PlainPath;
        StringName resting = "idle";
        EveryFrame.While(sprite, () =>
        {
            var path = CopyAbilityState.Ability(player)?.BodyPath ?? PlainPath;
            if (path != shownPath)
            {
                shownPath = path;
                Switch(sprite, ResourceLoader.Load<SpriteFrames>(path));
            }

            StringName wanted = HasMouthFull(node.Entity) ? "full" : "idle";
            var wasResting = sprite.Animation == resting;
            if (wanted != resting) sprite.Set("resting", resting = wanted); // kirby_visuals.gd
            // Also gets him up when he's revived
            if (sprite.Animation != resting && (wasResting || (sprite.Animation == "die" && node.Entity.IsAlive)))
                sprite.Play(resting);
        });
    }

    /// <summary>Changes his look without restarting what he's doing.</summary>
    private static void Switch(AnimatedSprite2D sprite, SpriteFrames frames)
    {
        var (animation, frame, playing) = (sprite.Animation, sprite.Frame, sprite.IsPlaying());
        sprite.SpriteFrames = frames;
        sprite.Play(animation);
        sprite.Frame = Math.Min(frame, frames.GetFrameCount(animation) - 1);
        if (!playing) sprite.Pause();
    }

    private static bool HasMouthFull(Creature kirby) =>
        kirby.CombatState?.Creatures.Any(e => e.GetPower<InhaledPower>()?.Applier == kirby) == true;
}
