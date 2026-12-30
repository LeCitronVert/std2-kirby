using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Cook's attack: a big pot on the fire, in the middle of the enemies.</summary>
public static class CookingPot
{
    private const int Frames = 4; // Of the image, made by tools/build_assets.py
    private const int Loops = 2;
    private const float Scale = 8f;
    private const float FrameTime = 0.08f;
    private const float GrowTime = 0.15f;
    private const float FadeTime = 0.25f;

    /// <summary>Returns when it's done cooking.</summary>
    public static async Task Cook(IReadOnlyList<Creature> enemies)
    {
        if (NCombatRoom.Instance is not { } room) return;
        var positions = enemies.Select(room.GetCreatureNode).Where(node => node != null).Select(node => node!.VfxSpawnPosition).ToList();
        if (positions.Count == 0) return;

        var pot = new Sprite2D
        {
            Texture = ResourceLoader.Load<Texture2D>("vfx/cooking_pot.png".ImagePath()),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Hframes = Frames,
            Scale = Vector2.Zero,
        };
        room.CombatVfxContainer.AddChildSafely(pot);
        pot.GlobalPosition = positions.Aggregate((sum, position) => sum + position) / positions.Count;

        var tween = pot.CreateTween();
        tween.TweenProperty(pot, "scale", Vector2.One * Scale, GrowTime);
        for (var i = 1; i <= Frames * Loops; i++)
        {
            var frame = i % Frames;
            tween.TweenInterval(FrameTime);
            tween.TweenCallback(Callable.From(() => pot.Frame = frame));
        }
        tween.TweenProperty(pot, "modulate:a", 0f, FadeTime);
        tween.TweenCallback(Callable.From(pot.QueueFree));
        await Cmd.Wait(GrowTime + Frames * Loops * FrameTime);
    }
}
