using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Cutter's Boomerang cards: a spinning blade flies from Kirby to the furthest target, and comes back.</summary>
public static class CutterBlade
{
    // The image, made by tools/build_assets.py: the frames of the spin, in a row
    private const int Frames = 8;
    private const float FrameTime = 0.04f;

    private const float BladeScale = 4f;
    private const float FlightTime = 0.2f;
    private const float ReturnTime = 0.3f;

    /// <summary>Returns when it reaches the furthest target.</summary>
    public static async Task Throw(Creature kirby, IReadOnlyList<Creature> targets)
    {
        if (NCombatRoom.Instance is not { } room || room.GetCreatureNode(kirby) is not { } kirbyNode) return;
        var start = kirbyNode.VfxSpawnPosition;
        var ends = targets.Select(t => room.GetCreatureNode(t)?.VfxSpawnPosition).OfType<Vector2>().ToList();
        if (ends.Count == 0) return;

        var blade = new Sprite2D
        {
            Texture = ResourceLoader.Load<Texture2D>("vfx/cutter_blade.png".ImagePath()),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Hframes = Frames,
            Scale = Vector2.One * BladeScale,
        };
        room.CombatVfxContainer.AddChildSafely(blade);
        blade.GlobalPosition = start;

        var spin = blade.CreateTween().SetLoops();
        spin.TweenCallback(Callable.From(() => blade.Frame = (blade.Frame + 1) % Frames)).SetDelay(FrameTime);
        var flight = blade.CreateTween();
        flight.TweenProperty(blade, "global_position", ends.MaxBy(e => e.DistanceSquaredTo(start)), FlightTime);
        flight.TweenProperty(blade, "global_position", start, ReturnTime);
        flight.TweenCallback(Callable.From(blade.QueueFree));
        await Cmd.Wait(FlightTime);
    }
}
