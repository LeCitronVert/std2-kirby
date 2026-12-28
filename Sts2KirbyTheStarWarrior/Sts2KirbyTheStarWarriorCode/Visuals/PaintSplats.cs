using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Paint Blast: a drop of paint flies from Kirby to each enemy, and splats on it.</summary>
public static class PaintSplats
{
    // The image, made by tools/build_assets.py: a column per colour, the drop above the splat
    private const int Colors = 5;
    private const int CellSize = 32;

    private const float DropScale = 3f;
    private const float SplatScale = 7f;
    private const float FlightTime = 0.2f;
    private const float StayTime = 0.5f;
    private const float FadeTime = 0.4f;

    /// <summary>Returns when they splat.</summary>
    public static async Task Throw(Creature kirby, IReadOnlyList<Creature> enemies)
    {
        if (NCombatRoom.Instance is not { } room || room.GetCreatureNode(kirby) is not { } kirbyNode) return;
        var texture = ResourceLoader.Load<Texture2D>("vfx/paint_splats.png".ImagePath());
        for (var i = 0; i < enemies.Count; i++)
        {
            if (room.GetCreatureNode(enemies[i]) is not { } enemyNode) continue;
            var column = i % Colors * CellSize;
            var paint = new Sprite2D
            {
                Texture = texture,
                TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
                RegionEnabled = true,
                RegionRect = new Rect2(column, 0, CellSize, CellSize),
                Scale = Vector2.One * DropScale,
            };
            room.CombatVfxContainer.AddChildSafely(paint);
            paint.GlobalPosition = kirbyNode.VfxSpawnPosition;

            var tween = paint.CreateTween();
            tween.TweenProperty(paint, "global_position", enemyNode.VfxSpawnPosition, FlightTime);
            tween.TweenCallback(Callable.From(() => paint.RegionRect = new Rect2(column, CellSize, CellSize, CellSize)));
            tween.TweenProperty(paint, "scale", Vector2.One * SplatScale, 0.1f)
                .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            tween.TweenInterval(StayTime);
            tween.TweenProperty(paint, "modulate:a", 0f, FadeTime);
            tween.TweenCallback(Callable.From(paint.QueueFree));
        }
        await Cmd.Wait(FlightTime);
    }
}
