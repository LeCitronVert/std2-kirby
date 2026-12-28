using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Animal's attacks: claw marks on the enemy.</summary>
public static class AnimalClaws
{
    // The image, made by tools/build_assets.py: the quick marks (two frames each), above the big swipe's frames
    private const int Columns = 8;
    private const int Marks = 4;
    private const int MarkFrames = 2;
    private const int SwipeFrames = 4;

    private const float FrameTime = 0.06f;
    private const float MarkScale = 5f;
    private const float SwipeScale = 7f;

    /// <summary>One of the quick marks, a different one for each hit in a row.</summary>
    public static Task Scratch(Creature target, int hit) => Show(target, hit % Marks * MarkFrames, MarkFrames, MarkScale);

    public static Task Swipe(Creature target) => Show(target, Columns, SwipeFrames, SwipeScale);

    /// <summary>Returns after the first frame.</summary>
    private static async Task Show(Creature target, int firstFrame, int frames, float scale)
    {
        if (NCombatRoom.Instance is not { } room || room.GetCreatureNode(target) is not { } node) return;
        var claws = new Sprite2D
        {
            Texture = ResourceLoader.Load<Texture2D>("vfx/animal_claws.png".ImagePath()),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Hframes = Columns,
            Vframes = 2,
            Frame = firstFrame,
            Scale = Vector2.One * scale,
        };
        room.CombatVfxContainer.AddChildSafely(claws);
        claws.GlobalPosition = node.VfxSpawnPosition;

        var tween = claws.CreateTween();
        tween.TweenInterval(FrameTime);
        for (var i = 1; i < frames; i++)
        {
            var frame = firstFrame + i;
            tween.TweenCallback(Callable.From(() => claws.Frame = frame));
            tween.TweenInterval(FrameTime);
        }
        tween.TweenCallback(Callable.From(claws.QueueFree));
        await Cmd.Wait(FrameTime);
    }
}
