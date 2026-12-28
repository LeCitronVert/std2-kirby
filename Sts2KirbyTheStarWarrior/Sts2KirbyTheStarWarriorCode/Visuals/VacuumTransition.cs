using Godot;
using MegaCrit.Sts2.Core.Nodes;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// Kirby's start-of-run transition: the screen is sucked out to the left, harder and harder, and leaves it all black but
/// for Kirby's outline and face. He waves at us, then runs off to the right.
/// </summary>
public static class VacuumTransition
{
    /// <summary>
    /// How <see cref="VacuumTransitionPatch"/> recognizes Kirby's transition. The game loads it too: a plain fade to black.
    /// </summary>
    public const string MaterialPath = $"{MainFile.ResPath}/materials/kirby_transition_mat.tres";

    private const string ShaderPath = $"{MainFile.ResPath}/shaders/vacuum.gdshader";

    /// <summary>One row, made by tools/build_assets.py: the wave, then the run.</summary>
    private const string KirbyPath = $"{MainFile.ResPath}/images/transition/kirby_lines.png";
    private const int WaveFrames = 3;
    private const int RunFrames = 8;
    private const int FrameHeight = 26;

    private const float VacuumSeconds = 1.3f;
    private const float AppearSeconds = 0.2f;
    private const float WaveSeconds = 1.1f;
    private const float RunSeconds = 0.8f;
    private const float WaveFrameSeconds = 0.09f;
    private const float RunFrameSeconds = 0.045f;

    /// <summary>A share of the screen's height.</summary>
    private const float KirbyHeight = 0.34f;

    /// <summary>Over all of the game's interface.</summary>
    private const int Layer = 100;

    /// <summary>Leaves the screen black, like the game's own.</summary>
    public static async Task Play(NTransition transition, CancellationToken? cancelToken)
    {
        CanvasLayer? layer = null;
        try
        {
            var screen = transition.GetViewportRect().Size;
            // A picture of it: the shader can't read the real one through the blurred menus
            var picture = ImageTexture.CreateFromImage(transition.GetViewport().GetTexture().GetImage());
            var vacuum = new ShaderMaterial { Shader = GD.Load<Shader>(ShaderPath) };
            vacuum.SetShaderParameter("progress", 0f);
            vacuum.SetShaderParameter("aspect", screen.X / screen.Y);

            layer = new CanvasLayer { Layer = Layer };
            // Also keeps the mouse off the screen behind
            layer.AddChild(new TextureRect
            {
                Texture = picture,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                Size = screen,
                Material = vacuum,
                MouseFilter = Control.MouseFilterEnum.Stop,
            });
            var kirby = CreateKirby(screen);
            layer.AddChild(kirby);
            transition.AddChild(layer);

            // Behind the picture: what the game expects at the end
            await transition.FadeOut(0.05f, cancelToken: cancelToken);
            if (cancelToken is { IsCancellationRequested: true }) return;

            var tween = layer.CreateTween();
            tween.TweenProperty(vacuum, "shader_parameter/progress", 1f, VacuumSeconds);
            tween.TweenProperty(kirby, "modulate:a", 1f, AppearSeconds);
            tween.TweenMethod(Callable.From<float>(time => kirby.Frame = WaveFrame(time)), 0f, WaveSeconds, WaveSeconds);
            tween.TweenMethod(Callable.From<float>(time => kirby.Frame = WaveFrames + (int)(time / RunFrameSeconds) % RunFrames),
                0f, RunSeconds, RunSeconds);
            tween.Parallel().TweenProperty(kirby, "position:x", screen.X + kirby.Scale.X * FrameHeight, RunSeconds)
                .SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
            while (GodotObject.IsInstanceValid(tween) && tween.IsRunning() && cancelToken is not { IsCancellationRequested: true })
                await layer.ToSignal(layer.GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        catch (Exception e)
        {
            // The run has to start anyway
            MainFile.Logger.Error($"The start-of-run transition failed: {e}");
        }
        finally
        {
            layer?.QueueFree();
        }
    }

    private static Sprite2D CreateKirby(Vector2 screen)
    {
        var scale = Mathf.Max(1f, Mathf.Round(KirbyHeight * screen.Y / FrameHeight));
        return new Sprite2D
        {
            Texture = GD.Load<Texture2D>(KirbyPath),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Hframes = WaveFrames + RunFrames,
            Scale = new Vector2(scale, scale),
            Position = screen / 2f,
            Modulate = Colors.Transparent with { R = 1f, G = 1f, B = 1f },
        };
    }

    /// <summary>His arm goes down and up again: 0, 1, 2, 1, 0...</summary>
    private static int WaveFrame(float time)
    {
        const int last = WaveFrames - 1;
        return last - Math.Abs(last - (int)(time / WaveFrameSeconds) % (last * 2));
    }
}
