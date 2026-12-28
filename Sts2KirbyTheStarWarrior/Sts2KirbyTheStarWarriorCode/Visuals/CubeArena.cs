using Godot;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// The 3D world the cubes of <see cref="FailboatSequence"/> are thrown in, shown over the whole screen. It has its own small
/// physics: the game turns Godot's off (physics/3d/physics_engine is "Dummy"), so a RigidBody3D never moves there.
/// </summary>
public class CubeArena
{
    // The camera is set so that, at the player's depth, a unit is that many pixels of a 1080p screen
    public const float PixelsPerUnit = 100f;
    private const float CameraDistance = 12f;

    private const float CubeSize = 1f;
    private const float PlayerRadius = 0.9f;
    private const float Gravity = 14f;
    private const float FlightSeconds = 0.65f;
    private const float ThrowDistance = 13f;
    private const float Bounce = 0.55f;

    /// <summary>Slower than that, they roll or lean on something.</summary>
    private const float MinBounceSpeed = 3f;

    /// <summary>They bounce off invisible walls that far in front of and behind the player: closer to the camera, one could hide it all.</summary>
    private const float Depth = 3.5f;

    private const float StepSeconds = 1f / 120f;

    /// <summary>Longest time caught up in a frame, when the game stutters.</summary>
    private const float MaxFrameSeconds = 0.1f;

    private readonly Random _random = new(); // Only for show
    private readonly List<ThrownCube> _cubes = [];
    private readonly SubViewport _world;
    private readonly Mesh _mesh;
    private readonly Vector3 _player;
    private readonly float _floorY;
    private float _late;

    /// <summary>Called when a cube bounces off anything, with how fast it hit it.</summary>
    public Action<float>? Bounced { get; init; }

    /// <param name="layer">Where to show it.</param>
    /// <param name="mesh">A cube of any size.</param>
    /// <param name="player">The center of whoever they're thrown at.</param>
    /// <param name="floorY">The height of their feet.</param>
    public CubeArena(CanvasLayer layer, Mesh mesh, Vector3 player, float floorY)
    {
        (_mesh, _player, _floorY) = (mesh, player, floorY);
        var container = new SubViewportContainer { Stretch = true, MouseFilter = Control.MouseFilterEnum.Ignore };
        container.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        _world = new SubViewport { OwnWorld3D = true, TransparentBg = true, HandleInputLocally = false, Msaa3D = Viewport.Msaa.Msaa4X };
        container.AddChild(_world);
        layer.AddChild(container);

        _world.AddChild(new Camera3D
        {
            Position = new Vector3(0f, 0f, CameraDistance),
            Fov = Mathf.RadToDeg(2f * Mathf.Atan(1080f / PixelsPerUnit / 2f / CameraDistance)),
            Current = true,
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Color,
                BackgroundColor = Colors.Transparent,
                AmbientLightSource = Godot.Environment.AmbientSource.Color,
                AmbientLightColor = Colors.White,
                AmbientLightEnergy = 0.7f,
            },
        });
        _world.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-45f, -30f, 0f), LightEnergy = 0.8f });
    }

    /// <summary>Throws one at the player, from out of the screen.</summary>
    public void Throw()
    {
        if (!GodotObject.IsInstanceValid(_world)) return;
        // Anywhere around them, except through the floor or from behind
        var angle = Mathf.Lerp(0f, Mathf.Pi, _random.NextSingle());
        var direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), Mathf.Lerp(0f, 0.6f, _random.NextSingle())).Normalized();
        var start = _player + direction * ThrowDistance;
        var aim = _player + Spread() * PlayerRadius * 0.5f;
        var velocity = (aim - start) / FlightSeconds + Vector3.Up * Gravity * FlightSeconds / 2f; // On target despite falling

        var bounds = _mesh.GetAabb();
        var scale = CubeSize / bounds.GetLongestAxisSize();
        var node = new Node3D { Position = start, Rotation = Spread() * Mathf.Pi };
        node.AddChild(new MeshInstance3D { Mesh = _mesh, Scale = Vector3.One * scale, Position = -bounds.GetCenter() * scale });
        _world.AddChild(node);
        _cubes.Add(new ThrownCube(node, CubeSize, start, velocity, Spread() * 10f));
    }

    /// <summary>Moves everything. Returns how many cubes hit the player.</summary>
    public int Advance(double seconds)
    {
        if (!GodotObject.IsInstanceValid(_world)) return 0;
        var hits = 0;
        for (_late += Mathf.Min((float)seconds, MaxFrameSeconds); _late >= StepSeconds; _late -= StepSeconds) hits += Step();
        foreach (var cube in _cubes) cube.Show();
        return hits;
    }

    private int Step()
    {
        var hits = 0;
        for (var i = 0; i < _cubes.Count; i++)
        {
            var cube = _cubes[i];
            cube.Move(StepSeconds, Gravity);
            if (HitPlayer(cube)) hits++;
            for (var j = 0; j < i; j++) Report(HitEachOther(cube, _cubes[j]));
            HitWalls(cube);
            Report(cube.HitFloor(_floorY));
        }
        return hits;
    }

    private void Report(float speed)
    {
        if (speed >= MinBounceSpeed) Bounced?.Invoke(speed);
    }

    /// <summary>Only on the way out: they are thrown from further.</summary>
    private static void HitWalls(ThrownCube cube)
    {
        if (Mathf.Abs(cube.Position.Z) < Depth || cube.Position.Z * cube.Velocity.Z <= 0f) return;
        cube.Push(Vector3.Back * -cube.Velocity.Z * (1f + Bounce), Vector3.Zero);
    }

    private bool HitPlayer(ThrownCube cube)
    {
        var offset = cube.Position - _player;
        var depth = PlayerRadius + cube.Radius - offset.Length();
        if (depth <= 0f || offset.IsZeroApprox()) return false;
        var normal = offset.Normalized();
        cube.Position += normal * depth;
        var speed = cube.Velocity.Dot(normal);
        if (speed >= 0f) return false;
        cube.Push(normal * -speed * (1f + Bounce), Vector3.Zero);
        if (speed > -MinBounceSpeed) return false; // Rolling off them
        cube.AddSpin(Spread() * 8f);
        Report(-speed);
        return true;
    }

    /// <summary>Returns how fast.</summary>
    private static float HitEachOther(ThrownCube a, ThrownCube b)
    {
        var offset = a.Position - b.Position;
        var reach = a.Radius + b.Radius;
        if (offset.LengthSquared() >= reach * reach || offset.IsZeroApprox()) return 0f;
        var normal = offset.Normalized();
        var apart = normal * (reach - offset.Length()) * 0.25f;
        a.Position += apart;
        b.Position -= apart;
        var speed = (a.Velocity - b.Velocity).Dot(normal);
        if (speed >= 0f) return 0f;
        var push = normal * -speed * (1f + Bounce) / 2f;
        // At the point where they touch, off-center for one of them: they make each other spin
        var arm = new Vector3(-normal.Z, normal.X, normal.Y) * 0.1f;
        a.Push(push, arm);
        b.Push(-push, arm);
        return -speed;
    }

    /// <summary>-1 to 1 on each axis.</summary>
    private Vector3 Spread() => new(_random.NextSingle() * 2f - 1f, _random.NextSingle() * 2f - 1f, _random.NextSingle() * 2f - 1f);
}
