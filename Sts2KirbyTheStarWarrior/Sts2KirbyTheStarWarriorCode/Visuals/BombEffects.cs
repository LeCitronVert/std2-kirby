using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>Bomb's effects: bombs thrown or rolled at enemies, and explosions. Also makes the bombs of <see cref="BombList"/>.</summary>
public static class BombEffects
{
    // The image, made by tools/build_assets.py: the bomb's burning fuse, above the explosion
    public const int FuseFrames = 4;
    private const int Rows = 2;
    private const int ExplosionFrame = 4;
    private const int ExplosionFrames = 4;
    private static readonly Vector2 BombOffset = new(0f, -9f); // Puts the bomb itself, without its fuse, on the node's position

    private const string ExplosionSfx = "event:/sfx/enemy/enemy_attacks/living_fog/living_fog_explode";
    private const float BombScale = 4f;
    private const float ExplosionScale = 10f;
    private const float ExplosionFrameTime = 0.07f;
    private const float FlightTime = 0.25f;
    private const float ThrowHeight = 180f;

    /// <summary>One bomb per enemy, in an arc. Returns when they land.</summary>
    public static async Task Throw(Creature kirby, IReadOnlyList<Creature> targets, bool explodes = true) =>
        await Send(kirby, targets, ThrowHeight, explodes);

    /// <summary>Returns when it hits.</summary>
    public static async Task Roll(Creature kirby, Creature target) => await Send(kirby, [target], 0f, true);

    public static void Explode(Creature target)
    {
        if (NCombatRoom.Instance?.GetCreatureNode(target) is not { } node) return;
        SfxCmd.Play(ExplosionSfx);
        var explosion = Create(ExplosionFrame, ExplosionScale);
        Add(explosion, node.VfxSpawnPosition);
        var tween = explosion.CreateTween();
        for (var i = 1; i < ExplosionFrames; i++)
        {
            var frame = ExplosionFrame + i;
            tween.TweenInterval(ExplosionFrameTime);
            tween.TweenCallback(Callable.From(() => explosion.Frame = frame));
        }
        tween.TweenInterval(ExplosionFrameTime);
        tween.TweenCallback(Callable.From(explosion.QueueFree));
    }

    public static Sprite2D CreateBomb(float scale)
    {
        var bomb = Create(0, scale);
        bomb.Offset = BombOffset;
        return bomb;
    }

    private static async Task Send(Creature kirby, IReadOnlyList<Creature> targets, float height, bool explodes)
    {
        if (NCombatRoom.Instance is not { } room || room.GetCreatureNode(kirby) is not { } from) return;
        var start = from.VfxSpawnPosition;
        foreach (var target in targets)
        {
            if (room.GetCreatureNode(target) is not { } to) continue;
            var end = to.VfxSpawnPosition;
            var bomb = CreateBomb(BombScale);
            Add(bomb, start);
            var tween = bomb.CreateTween();
            tween.TweenMethod(Callable.From<float>(progress =>
            {
                bomb.GlobalPosition = start.Lerp(end, progress) + Vector2.Up * height * Mathf.Sin(progress * Mathf.Pi);
                bomb.Rotation = progress * Mathf.Tau * Mathf.Sign(end.X - start.X);
            }), 0f, 1f, FlightTime);
            tween.TweenCallback(Callable.From(bomb.QueueFree));
        }
        await Cmd.Wait(FlightTime);
        if (!explodes) return;
        foreach (var target in targets) Explode(target);
    }

    private static void Add(Sprite2D sprite, Vector2 position)
    {
        NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(sprite);
        sprite.GlobalPosition = position;
    }

    private static Sprite2D Create(int frame, float scale) => new()
    {
        Texture = ResourceLoader.Load<Texture2D>("vfx/bomb_effects.png".ImagePath()),
        TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
        Hframes = FuseFrames,
        Vframes = Rows,
        Frame = frame,
        Scale = Vector2.One * scale,
    };
}
