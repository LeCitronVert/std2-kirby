using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Stone's uppercuts: a stone or golden fist comes up from under the enemy.</summary>
public static class StoneFist
{
    // The image, made by tools/build_assets.py: the stone fist, then the golden one
    private const int Fists = 2;
    private const float StoneScale = 6f;
    private const float GoldenScale = 9f;

    private const float RiseHeight = 260f;
    private const float RiseTime = 0.12f;
    private const float FadeTime = 0.25f;

    /// <summary>Returns when it hits.</summary>
    public static async Task Uppercut(Creature target, bool isGolden)
    {
        if (NCombatRoom.Instance is not { } room || room.GetCreatureNode(target) is not { } node) return;
        var end = node.VfxSpawnPosition;
        var fist = new Sprite2D
        {
            Texture = ResourceLoader.Load<Texture2D>("vfx/stone_fist.png".ImagePath()),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Hframes = Fists,
            Frame = isGolden ? 1 : 0,
            Scale = Vector2.One * (isGolden ? GoldenScale : StoneScale),
        };
        room.CombatVfxContainer.AddChildSafely(fist);
        fist.GlobalPosition = end + Vector2.Down * RiseHeight;

        var tween = fist.CreateTween();
        tween.TweenProperty(fist, "global_position", end, RiseTime);
        tween.TweenProperty(fist, "modulate:a", 0f, FadeTime);
        tween.TweenCallback(Callable.From(fist.QueueFree));
        await Cmd.Wait(RiseTime);
    }
}
