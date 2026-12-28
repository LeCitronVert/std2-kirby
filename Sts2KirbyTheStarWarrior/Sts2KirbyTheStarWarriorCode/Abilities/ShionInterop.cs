using System.Runtime.CompilerServices;
using BaseLib.Utils.ModInterop;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Link to the Shion mod, without a hard dependency: BaseLib replaces the bodies when that mod is loaded.
/// </summary>
[ModInterop("ShionTheBruiser")]
public static class ShionInterop
{
    private const string Slal = "ShionTheBruiser.ShionTheBruiserCode.Helper.SlalMechanicsHelper";
    private const string Seels = "ShionTheBruiser.ShionTheBruiserCode.Helper.SeelsMechanicsHelper";

    /// <summary>Makes Novel cards work for a creature that isn't Slal.</summary>
    [InteropTarget(Slal, "EnsureCreatureHasNovelTracker")]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Task EnsureCreatureHasNovelTracker(Creature creature) => Task.CompletedTask;

    [InteropTarget(Slal, "AddNovel")]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void AddNovel(CardModel card)
    {
    }

    /// <summary>Blood is capped by missing HP.</summary>
    [InteropTarget(Seels, "GainBlood")]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static Task GainBlood(PlayerChoiceContext choiceContext, Creature creature, decimal amount, CardModel? source) =>
        Task.CompletedTask;
}
