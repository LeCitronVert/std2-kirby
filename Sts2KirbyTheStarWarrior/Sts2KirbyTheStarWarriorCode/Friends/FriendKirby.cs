using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using MegaCrit.Sts2.Core.Nodes.Combat;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Friends;

/// <summary>The other Kirby that Call Friend! brings: a pet with an ability of its own (<see cref="FriendPower"/>). It never acts on its own turn.</summary>
public class FriendKirby() : CustomPetModel(true)
{
    /// <summary>Set before he joins the fight.</summary>
    public CopyAbility Ability { get; set; } = CopyAbilities.Copy;

    /// <summary>His colours: a row of palettes.png. Visual only.</summary>
    public int Palette { get; set; }

    public override int MinInitialHp => 1;
    public override int MaxInitialHp => 1;
    public override bool HasDeathSfx => false;
    public override bool ShouldShowInCompendium => false;

    /// <summary>His body is made here, not loaded from the game's folders.</summary>
    public override IEnumerable<string> AssetPaths => [];

    public override NCreatureVisuals CreateCustomVisuals() =>
        NodeFactory<NCreatureVisuals>.CreateFromScene($"{MainFile.ResPath}/scenes/kirby_character.tscn");
}
