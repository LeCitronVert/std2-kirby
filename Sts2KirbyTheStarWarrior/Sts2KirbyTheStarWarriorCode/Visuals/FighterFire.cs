using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Fighter's attacks: a fire shot that flies from Kirby to the enemy, or flames that rise on it.</summary>
public static class FighterFire
{
    // The image, made by tools/build_assets.py: the shot's frames, above the rising flames'. The last ones are it going out
    private const int Frames = 3;
    private const int ShotRow = 0;
    private const int RisingRow = 1;

    private const float FlightTime = 0.15f;
    private const float FadeFrameTime = 0.07f;
    private const float RisingScale = 5f;
    private const float RisingHeight = 160f;
    private const float RisingTime = 0.1f;

    /// <summary>Returns when it hits.</summary>
    public static async Task Shoot(Creature kirby, Creature target, float scale)
    {
        if (NCombatRoom.Instance is not { } room || room.GetCreatureNode(kirby) is not { } from
            || room.GetCreatureNode(target) is not { } to) return;
        Fly(room, ShotRow, scale, from.VfxSpawnPosition, to.VfxSpawnPosition, FlightTime);
        await Cmd.Wait(FlightTime);
    }

    /// <summary>Returns when they're up.</summary>
    public static async Task Rise(Creature target)
    {
        if (NCombatRoom.Instance is not { } room || room.GetCreatureNode(target) is not { } node) return;
        var middle = node.VfxSpawnPosition;
        Fly(room, RisingRow, RisingScale, middle + Vector2.Down * RisingHeight / 2, middle + Vector2.Up * RisingHeight / 2, RisingTime);
        await Cmd.Wait(RisingTime);
    }

    private static void Fly(NCombatRoom room, int row, float scale, Vector2 start, Vector2 end, float time)
    {
        var fire = new Sprite2D
        {
            Texture = ResourceLoader.Load<Texture2D>("vfx/fighter_fire.png".ImagePath()),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Hframes = Frames,
            Vframes = 2,
            Frame = row * Frames,
            Scale = Vector2.One * scale,
        };
        room.CombatVfxContainer.AddChildSafely(fire);
        fire.GlobalPosition = start;

        var tween = fire.CreateTween();
        tween.TweenProperty(fire, "global_position", end, time);
        for (var i = 1; i < Frames; i++)
        {
            var frame = row * Frames + i;
            tween.TweenCallback(Callable.From(() => fire.Frame = frame));
            tween.TweenInterval(FadeFrameTime);
        }
        tween.TweenCallback(Callable.From(fire.QueueFree));
    }
}
