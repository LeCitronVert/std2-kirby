using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Beam's effects: a whip of orbs, a shot, lightning on an enemy, and an orb that grows on Kirby.</summary>
public static class BeamEffects
{
    /// <summary>How long after its start an effect hits.</summary>
    public const float HitTime = 0.15f;

    // The image, made by tools/build_assets.py: the orb's sizes, above the shot and the lightning's frames
    private const int Columns = 4;
    private const int Rows = 2;
    private const int OrbSizes = 4;
    private const int ShotFrame = 4;
    private const int LightningFrame = 5;
    private const int LightningFrames = 3;

    private const float OrbScale = 3f;
    private const float ShotScale = 4f;
    private const float LightningScale = 10f;
    private const float ChargeScale = 5f;
    private const int WhipOrbs = 8;
    private const float WhipHeight = 140f;
    private const float LightningFrameTime = 0.07f;
    private const float ChargeFrameTime = 0.08f;
    private const float FadeTime = 0.2f;

    /// <summary>Orbs that appear one after the other, in an arc from Kirby to the enemy.</summary>
    public static void Whip(Creature kirby, Creature target)
    {
        if (Position(kirby) is not { } start || Position(target) is not { } end) return;
        for (var i = 1; i <= WhipOrbs; i++)
        {
            var progress = (float)i / WhipOrbs;
            var position = start.Lerp(end, progress) + Vector2.Up * WhipHeight * Mathf.Sin(progress * Mathf.Pi);
            if (Add((i - 1) * OrbSizes / WhipOrbs, OrbScale, position) is not { } orb) return;
            orb.Visible = false;
            var tween = orb.CreateTween();
            tween.TweenInterval(HitTime * progress);
            tween.TweenCallback(Callable.From(() => orb.Visible = true));
            FadeOut(tween, orb);
        }
    }

    public static void Shoot(Creature kirby, Creature target)
    {
        if (Position(kirby) is not { } start || Position(target) is not { } end) return;
        if (Add(ShotFrame, ShotScale, start) is not { } shot) return;
        shot.Rotation = (end - start).Angle();
        var tween = shot.CreateTween();
        tween.TweenProperty(shot, "global_position", end, HitTime);
        FadeOut(tween, shot);
    }

    public static void Zap(Creature target)
    {
        if (Position(target) is { } position) Animate(LightningFrame, LightningFrames, LightningScale, position, LightningFrameTime);
    }

    public static void Charge(Creature kirby)
    {
        if (Position(kirby) is { } position) Animate(0, OrbSizes, ChargeScale, position, ChargeFrameTime);
    }

    private static void Animate(int firstFrame, int frames, float scale, Vector2 position, float frameTime)
    {
        if (Add(firstFrame, scale, position) is not { } sprite) return;
        var tween = sprite.CreateTween();
        for (var i = 1; i < frames; i++)
        {
            var frame = firstFrame + i;
            tween.TweenInterval(frameTime);
            tween.TweenCallback(Callable.From(() => sprite.Frame = frame));
        }
        FadeOut(tween, sprite);
    }

    private static Vector2? Position(Creature creature) => NCombatRoom.Instance?.GetCreatureNode(creature)?.VfxSpawnPosition;

    private static Sprite2D? Add(int frame, float scale, Vector2 position)
    {
        if (NCombatRoom.Instance is not { } room) return null;
        var sprite = new Sprite2D
        {
            Texture = ResourceLoader.Load<Texture2D>("vfx/beam_effects.png".ImagePath()),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Hframes = Columns,
            Vframes = Rows,
            Frame = frame,
            Scale = Vector2.One * scale,
        };
        room.CombatVfxContainer.AddChildSafely(sprite);
        sprite.GlobalPosition = position;
        return sprite;
    }

    private static void FadeOut(Tween tween, Sprite2D sprite)
    {
        tween.TweenProperty(sprite, "modulate:a", 0f, FadeTime);
        tween.TweenCallback(Callable.From(sprite.QueueFree));
    }
}
