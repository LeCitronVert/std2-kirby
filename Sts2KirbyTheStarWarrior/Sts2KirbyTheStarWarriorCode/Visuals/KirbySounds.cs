using BaseLib.Audio;
using Godot;
using MegaCrit.Sts2.Core.Helpers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>The mod's own sounds (audio, made by tools/build_media.py), at the game's volumes. Local only.</summary>
public static class KirbySounds
{
    public static readonly ModSound BeamAttack = new($"{MainFile.ResPath}/audio/beam_attack.ogg");

    /// <summary>As music: it takes the place of the game over one.</summary>
    private static readonly ModSound DeathJingle = new($"{MainFile.ResPath}/audio/death_jingle.ogg", ModAudio.SoundType.Music);

    private static AudioStreamPlayer? _jingle;

    public static void Play(ModSound sound)
    {
        if (CanPlay(sound)) ModAudio.PlaySoundInRun(sound);
    }

    /// <summary>Does nothing if it's already playing.</summary>
    public static void PlayDeathJingle()
    {
        if (!CanPlay(DeathJingle) || IsJinglePlaying()) return;
        _jingle = ModAudio.PlaySoundInRun(DeathJingle);
    }

    /// <summary>BaseLib shares its players between mods: the stream tells whether this one is still ours.</summary>
    private static bool IsJinglePlaying() =>
        _jingle != null && GodotObject.IsInstanceValid(_jingle) && _jingle.Playing && _jingle.Stream?.ResourcePath == DeathJingle.File;

    private static bool CanPlay(ModSound sound) => !NonInteractiveMode.IsActive && ResourceLoader.Exists(sound.File);
}
