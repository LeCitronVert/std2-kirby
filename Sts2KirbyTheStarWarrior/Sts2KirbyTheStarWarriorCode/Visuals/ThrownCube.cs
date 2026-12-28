using Godot;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>A cube of <see cref="CubeArena"/>: what it looks like and how it moves. All of them weigh 1.</summary>
public class ThrownCube(Node3D node, float size, Vector3 position, Vector3 velocity, Vector3 spin)
{
    private const float FloorBounce = 0.5f;
    private const float FloorFriction = 0.5f;

    /// <summary>Below that speed, a contact with the floor doesn't bounce: it would shake forever.</summary>
    private const float RestSpeed = 0.8f;

    /// <summary>How hard it is to spin. The same around any axis for a cube, which keeps the physics simple.</summary>
    private readonly float _inertia = size * size / 6f;

    private Basis _basis = node.Basis.Orthonormalized();

    public Vector3 Position { get; set; } = position;
    public Vector3 Velocity { get; private set; } = velocity;
    private Vector3 Spin { get; set; } = spin;

    /// <summary>For the contacts with anything but the floor, where it counts as a ball. Between its faces and its corners.</summary>
    public float Radius => size * 0.6f;

    public void Move(float delta, float gravity)
    {
        Velocity += Vector3.Down * gravity * delta;
        Position += Velocity * delta;
        if (Spin.LengthSquared() > 1e-6f) _basis = (new Basis(Spin.Normalized(), Spin.Length() * delta) * _basis).Orthonormalized();
    }

    /// <summary>Each corner under the floor pushes back, so it tumbles and ends up flat on a face. Returns how fast it fell on it.</summary>
    public float HitFloor(float floorY)
    {
        var (deepest, impact) = (0f, 0f);
        for (var i = 0; i < 8; i++)
        {
            var arm = _basis * (new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1) * size / 2f);
            var depth = floorY - (Position.Y + arm.Y);
            if (depth <= 0f) continue;
            deepest = Mathf.Max(deepest, depth);

            var speed = Velocity + Spin.Cross(arm);
            if (speed.Y >= 0f) continue;
            impact = Mathf.Max(impact, -speed.Y);
            var bounce = speed.Y < -RestSpeed ? FloorBounce : 0f;
            var push = -(1f + bounce) * speed.Y / Resistance(arm, Vector3.Up);
            Push(Vector3.Up * push, arm);

            var slide = new Vector3(speed.X, 0f, speed.Z);
            if (slide.LengthSquared() < 1e-6f) continue;
            var direction = slide.Normalized();
            Push(-direction * Mathf.Min(slide.Length() / Resistance(arm, direction), FloorFriction * push), arm);
        }
        if (deepest <= 0f) return 0f;
        Position += Vector3.Up * deepest * 0.5f;
        Spin *= 0.985f;
        return impact;
    }

    /// <summary>Changes its speed at once, and its spin if it's not pushed through its center.</summary>
    public void Push(Vector3 impulse, Vector3 arm)
    {
        Velocity += impulse;
        Spin += arm.Cross(impulse) / _inertia;
    }

    public void AddSpin(Vector3 spin) => Spin += spin;

    public void Show() => node.Transform = new Transform3D(_basis, Position);

    private float Resistance(Vector3 arm, Vector3 direction) => 1f + arm.Cross(direction).LengthSquared() / _inertia;
}
