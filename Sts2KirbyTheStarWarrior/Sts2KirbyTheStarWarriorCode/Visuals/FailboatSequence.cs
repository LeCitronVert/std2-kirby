using Godot;
using MegaCrit.Sts2.Core.Audio.Debug;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Saves;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// What overusing BeAm AtTaCk leads to: once its beam is over, a fade to black, a video, then back to the fight, where cubes are
/// thrown at the player (<see cref="CubeArena"/>). Visual only: the card does the killing, once this returns. Every player of a
/// multiplayer game sees it.
/// </summary>
public static class FailboatSequence
{
    private const string VideoPath = $"{MainFile.ResPath}/video/failboat_gameover.ogv";
    private const string CubePath = $"{MainFile.ResPath}/models/failboat_cube.fbx";

    /// <summary>In case the beam or the video never ends.</summary>
    private const double MaxBeamSeconds = 5;
    private const double MaxVideoSeconds = 14;

    private const double ToBlackSeconds = 0.8;
    private const double FromBlackSeconds = 0.4;

    // A few cubes one by one, then all the others
    private const double WarmUpSeconds = 1.5;
    private const double SecondsBetweenFirstCubes = 0.5;
    private const double BarrageSeconds = 3;
    private const int CubeCount = 64;

    /// <summary>For the last ones to land.</summary>
    private const double LastFlightSeconds = 0.8;
    private const double SecondsBetweenHits = 0.25;

    // The sound of the bounces. There can be hundreds in a second: beyond that rate, they'd be noise
    private const ulong MillisecondsBetweenSounds = 45;
    private const float LoudestBounceSpeed = 22f;

    /// <summary>After the player's death.</summary>
    private const double FadeDelay = 1.5;
    private const double FadeSeconds = 0.8;

    private static ulong _nextSound;

    /// <param name="target">Who they're thrown at.</param>
    /// <param name="beam">The card's beam, waited for.</param>
    public static async Task Play(Creature target, Node? beam)
    {
        if (NonInteractiveMode.IsActive || NRun.Instance is not { } run) return;
        await WaitWhile(() => GodotObject.IsInstanceValid(beam) && beam!.IsInsideTree(), MaxBeamSeconds);

        var layer = new CanvasLayer { Layer = 90 };
        run.AddChild(layer);
        CubeArena? arena = null;
        try
        {
            var black = new ColorRect { Color = Colors.Black, Modulate = Colors.Transparent, MouseFilter = Control.MouseFilterEnum.Stop };
            black.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            layer.AddChild(black);
            await Fade(black, 1f, ToBlackSeconds);
            NAudioManager.Instance?.SetBgmVol(0f);
            // Under the black, so that loading the cubes doesn't show
            arena = CreateArena(layer, target);
            layer.MoveChild(black, -1);
            await PlayVideo(black);
            _ = black.CreateTween().TweenProperty(black, "modulate:a", 0f, FromBlackSeconds);
            if (arena != null) await ThrowCubes(arena, target);
        }
        finally
        {
            NAudioManager.Instance?.SetBgmVol(SaveManager.Instance.SettingsSave.VolumeBgm);
            if (GodotObject.IsInstanceValid(layer)) FadeOut(layer, arena);
        }
    }

    private static async Task PlayVideo(Control screen)
    {
        if (!ResourceLoader.Exists(VideoPath)) return;
        var frame = new AspectRatioContainer { Ratio = 16f / 9f };
        frame.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        var video = new VideoStreamPlayer
        {
            Stream = ResourceLoader.Load<VideoStream>(VideoPath),
            Expand = true,
            // The game already applies the master volume, to the whole bus
            VolumeDb = Mathf.LinearToDb(SaveManager.Instance.SettingsSave.VolumeSfx),
        };
        frame.AddChild(video);
        screen.AddChild(frame);
        video.Play();
        await WaitWhile(() => GodotObject.IsInstanceValid(video) && video.IsPlaying(), MaxVideoSeconds);
        if (GodotObject.IsInstanceValid(frame)) frame.QueueFree();
    }

    /// <summary>Null when there's nobody or nothing to throw.</summary>
    private static CubeArena? CreateArena(CanvasLayer layer, Creature target)
    {
        if (NCombatRoom.Instance?.GetCreatureNode(target) is not { } node || LoadCube() is not { } mesh) return null;
        return new CubeArena(layer, mesh, ToWorld(node, node.VfxSpawnPosition), ToWorld(node, node.GetBottomOfHitbox()).Y)
        {
            Bounced = PlayBounce,
        };
    }

    /// <summary>The game's blunt hit, louder for a faster cube.</summary>
    private static void PlayBounce(float speed)
    {
        var now = Time.GetTicksMsec();
        if (now < _nextSound) return;
        _nextSound = now + MillisecondsBetweenSounds;
        var volume = Mathf.Lerp(0.2f, 0.8f, Mathf.Min(speed / LoudestBounceSpeed, 1f));
        NDebugAudioManager.Instance?.Play(TmpSfx.bluntAttack, volume, PitchVariance.TooMuch);
    }

    private static async Task ThrowCubes(CubeArena arena, Creature target)
    {
        var node = NCombatRoom.Instance?.GetCreatureNode(target);
        var (elapsed, thrown, nextHit) = (0.0, 0, 0.0);
        while (elapsed < WarmUpSeconds + BarrageSeconds + LastFlightSeconds)
        {
            for (; thrown < CubesDue(elapsed); thrown++) arena.Throw();
            var delta = await NextFrame();
            elapsed += delta;
            if (arena.Advance(delta) == 0 || elapsed < nextHit || node == null || !GodotObject.IsInstanceValid(node)) continue;
            nextHit = elapsed + SecondsBetweenHits;
            node.SetAnimationTrigger("Hit");
        }
    }

    private static int CubesDue(double elapsed)
    {
        var first = 1 + (int)(Math.Min(elapsed, WarmUpSeconds) / SecondsBetweenFirstCubes);
        var barrage = Math.Clamp((elapsed - WarmUpSeconds) / BarrageSeconds, 0, 1);
        return first + (int)(barrage * (CubeCount - first));
    }

    private static Mesh? LoadCube()
    {
        if (!ResourceLoader.Exists(CubePath)) return null;
        var model = ResourceLoader.Load<PackedScene>(CubePath).Instantiate();
        var mesh = model.FindChildren("*", nameof(MeshInstance3D), owned: false).OfType<MeshInstance3D>().FirstOrDefault()?.Mesh;
        model.QueueFree();
        return mesh;
    }

    /// <summary>Where a point of the fight is, at the player's depth.</summary>
    private static Vector3 ToWorld(NCreature node, Vector2 position)
    {
        var size = node.GetViewport().GetVisibleRect().Size;
        var fromCenter = (node.GetCanvasTransform() * position - size / 2f) * (1080f / size.Y) / CubeArena.PixelsPerUnit;
        return new Vector3(fromCenter.X, -fromCenter.Y, 0f);
    }

    /// <summary>Not waited for: the cubes keep moving while the player dies, then the engine removes the layer.</summary>
    private static void FadeOut(CanvasLayer layer, CubeArena? arena)
    {
        const double total = FadeDelay + FadeSeconds;
        var last = 0.0;
        var tween = layer.CreateTween().SetParallel();
        tween.TweenMethod(Callable.From<double>(now =>
        {
            arena?.Advance(now - last);
            last = now;
        }), 0.0, total, total);
        foreach (var child in layer.GetChildren().OfType<CanvasItem>())
            tween.TweenProperty(child, "modulate:a", 0f, FadeSeconds).SetDelay(FadeDelay);
        tween.Chain().TweenCallback(Callable.From(layer.QueueFree));
    }

    private static async Task Fade(CanvasItem item, float alpha, double seconds)
    {
        var tween = item.CreateTween();
        tween.TweenProperty(item, "modulate:a", alpha, seconds);
        await WaitWhile(() => GodotObject.IsInstanceValid(item) && tween.IsValid() && tween.IsRunning(), seconds + 1);
    }

    private static async Task WaitWhile(Func<bool> condition, double maxSeconds)
    {
        for (var elapsed = 0.0; elapsed < maxSeconds && condition();) elapsed += await NextFrame();
    }

    /// <summary>Its duration.</summary>
    private static async Task<double> NextFrame()
    {
        var tree = (SceneTree)Engine.GetMainLoop();
        await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
        return tree.Root.GetProcessDeltaTime();
    }
}
