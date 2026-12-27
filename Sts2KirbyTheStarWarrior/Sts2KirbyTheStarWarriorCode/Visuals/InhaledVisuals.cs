using System.Runtime.CompilerServices;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// The enemy flies into Kirby's mouth, stays out of sight while he holds it (its health bar and intent stay: it acts this
/// turn), then flies back to its place. Visual only: the enemy's node doesn't move, only what's drawn.
/// </summary>
public static class InhaledVisuals
{
    public const float PullTime = 0.45f;
    private const float ReleaseTime = 0.35f;
    private const float WindTime = 0.3f;

    /// <summary>Of Kirby's sprite, in its pixels, from his feet.</summary>
    private static readonly Vector2 Mouth = new(8f, -12f);

    /// <summary>Enemies that aren't back in place yet, and where that is.</summary>
    private static readonly ConditionalWeakTable<NCreature, Flight> Flights = [];

    private sealed class Flight(Node2D body)
    {
        public Node2D Body { get; } = body;
        public Vector2 Position { get; } = body.Position;
        public Vector2 Scale { get; } = body.Scale;
        public float Rotation { get; } = body.Rotation;
        public Tween? Tween { get; set; }
    }

    public static void Pull(Creature enemy, Creature? kirby)
    {
        if (NCombatRoom.Instance?.GetCreatureNode(enemy) is not { } node) return;
        if (kirby == null || NCombatRoom.Instance.GetCreatureNode(kirby) is not { } kirbyNode) return;

        var flight = Flights.GetValue(node, n => new Flight(n.Body));
        flight.Tween?.Kill();
        var mouth = kirbyNode.Body.ToGlobal(Mouth);
        Wind(kirbyNode, mouth, node.VfxSpawnPosition);

        var tween = flight.Tween = node.CreateTween().SetParallel().SetEase(Tween.EaseType.In).SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(flight.Body, "global_position", mouth, PullTime);
        tween.TweenProperty(flight.Body, "scale", flight.Scale * 0.05f, PullTime);
        tween.TweenProperty(flight.Body, "rotation", flight.Rotation - 0.6f, PullTime);
        tween.Chain().TweenCallback(Callable.From(() => node.Visuals.Visible = false));
    }

    public static void Release(Creature enemy)
    {
        if (NCombatRoom.Instance?.GetCreatureNode(enemy) is not { } node) return;
        if (!Flights.TryGetValue(node, out var flight)) return;
        flight.Tween?.Kill();
        node.Visuals.Visible = true;

        // Death effects take the body away
        if (!GodotObject.IsInstanceValid(flight.Body) || !node.Visuals.IsAncestorOf(flight.Body))
        {
            Flights.Remove(node);
            return;
        }
        var time = enemy.IsDead ? 0f : ReleaseTime;
        flight.Body.Rotation = flight.Rotation - Mathf.Tau;
        var tween = flight.Tween = node.CreateTween().SetParallel().SetEase(Tween.EaseType.Out).SetTrans(Tween.TransitionType.Quad);
        tween.TweenProperty(flight.Body, "position", flight.Position, time);
        tween.TweenProperty(flight.Body, "scale", flight.Scale, time);
        tween.TweenProperty(flight.Body, "rotation", flight.Rotation, time);
        tween.Chain().TweenCallback(Callable.From(() => Flights.Remove(node)));
    }

    /// <summary>Streaks of air from around the enemy, all ending in Kirby's mouth.</summary>
    private static void Wind(NCreature kirbyNode, Vector2 mouth, Vector2 enemy)
    {
        var toLocal = kirbyNode.GetGlobalTransform().AffineInverse();
        var reach = toLocal * enemy - toLocal * mouth;
        var starts = Enumerable.Range(-6, 13).Select(i => reach.Rotated(i * 0.05f)).ToArray();
        var wind = new CpuParticles2D
        {
            Position = toLocal * mouth,
            Amount = 26,
            Lifetime = WindTime,
            EmissionShape = CpuParticles2D.EmissionShapeEnum.DirectedPoints,
            EmissionPoints = starts,
            EmissionNormals = starts.Select(start => -start.Normalized()).ToArray(),
            Direction = Vector2.Right,
            Spread = 0f,
            Gravity = Vector2.Zero,
            InitialVelocityMin = reach.Length() / WindTime,
            InitialVelocityMax = reach.Length() / WindTime,
            ParticleFlagAlignY = true,
            Texture = new GradientTexture2D
            {
                Width = 5,
                Height = 90,
                FillFrom = Vector2.Zero,
                FillTo = Vector2.Down,
                Gradient = new Gradient
                {
                    Offsets = [0f, 0.5f, 1f],
                    Colors = [new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.8f), new Color(1f, 1f, 1f, 0f)],
                },
            },
        };
        kirbyNode.AddChild(wind);
        var tween = wind.CreateTween();
        tween.TweenInterval(PullTime);
        tween.TweenCallback(Callable.From(() => wind.Emitting = false));
        tween.TweenInterval(WindTime);
        tween.TweenCallback(Callable.From(wind.QueueFree));
    }
}
