using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Friends;

/// <summary>
/// The colours of the friends: Kirby's sprites with another of his palettes (images/sprites/palettes.png, a row each, made by
/// tools/build_assets.py with the bodies, which say what row they're drawn with). Abilities drawn with colours of their own
/// (Metal, U.F.O...) look the same. Visual only.
/// </summary>
public static class FriendColors
{
    private static readonly string PalettesPath = "sprites/palettes.png".ImagePath();
    private static readonly string ShaderPath = $"{MainFile.ResPath}/shaders/kirby_palette.gdshader";

    /// <summary>The first palette that no Kirby of the fight has right now, nor the ability's own.</summary>
    public static int PickUnused(ICombatState combatState, CopyAbility ability)
    {
        var used = new HashSet<int> { 0, Of(ability) }; // 0: plain Kirby's
        foreach (var player in combatState.Players)
        {
            if (CopyAbilityState.Ability(player) is { } worn) used.Add(Of(worn));
            foreach (var pet in player.Creature.Pets.Where(p => p.IsAlive))
                if (pet.Monster is FriendKirby friend) used.Add(friend.Palette);
        }
        var count = ResourceLoader.Load<Texture2D>(PalettesPath).GetHeight();
        return Enumerable.Range(0, count).FirstOrDefault(row => !used.Contains(row), count - 1);
    }

    /// <summary>Gives a creature's sprite the friend's body and colours.</summary>
    public static void Dress(AnimatedSprite2D sprite, FriendKirby friend)
    {
        sprite.SpriteFrames = ResourceLoader.Load<SpriteFrames>(friend.Ability.BodyPath);
        sprite.Play("idle");
        var material = new ShaderMaterial { Shader = ResourceLoader.Load<Shader>(ShaderPath) };
        material.SetShaderParameter("palettes", ResourceLoader.Load<Texture2D>(PalettesPath));
        material.SetShaderParameter("from_row", Of(friend.Ability));
        material.SetShaderParameter("to_row", friend.Palette);
        sprite.Material = material;
    }

    private static int Of(CopyAbility ability) =>
        ResourceLoader.Load<SpriteFrames>(ability.BodyPath).GetMeta("palette", 0).AsInt32();
}
