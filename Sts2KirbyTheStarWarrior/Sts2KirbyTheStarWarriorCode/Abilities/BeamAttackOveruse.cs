using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// The hidden count of BeAm AtTaCk uses, saved with the run. Per player: all their copies share it, and getting rid of one
/// doesn't reset it. Using it at <see cref="Limit"/> is fatal. It goes down by 1:
/// <list type="bullet">
/// <item>after 8 fights in a row without using it (6 with an upgraded one in the deck);</item>
/// <item>at the start of each Elite and Boss fight (and at the end too with an upgraded one).</item>
/// </list>
/// </summary>
public static class BeamAttackOveruse
{
    public const int Limit = 2;
    private const int CalmFights = 8;
    private const int CalmFightsUpgraded = 6;

    public static readonly SavedSpireField<Player, int> Uses = new(() => 0, "KirbyBeamAttackUses");

    /// <summary>Fights in a row without using it. -1 during the one where it was used.</summary>
    private static readonly SavedSpireField<Player, int> FightsWithout = new(() => 0, "KirbyBeamAttackFightsWithout");

    /// <summary>Whether their last death was from overusing it, for the game over text.</summary>
    public static readonly SpireField<Player, bool> WasGotten = new(() => false);

    /// <summary>Counts a use. True when it's one too many.</summary>
    public static bool Use(Player player)
    {
        var isFatal = Uses[player] >= Limit;
        Uses[player]++;
        FightsWithout[player] = -1;
        return isFatal;
    }

    public static void OnFightStart(Player player, RoomType room)
    {
        if (IsBigFight(room)) GoDown(player);
    }

    public static void OnFightEnd(Player player, RoomType room)
    {
        var isUpgraded = player.Deck.Cards.Any(c => c is BeamAttack { IsUpgraded: true });
        if (isUpgraded && IsBigFight(room)) GoDown(player);
        if (++FightsWithout[player] < (isUpgraded ? CalmFightsUpgraded : CalmFights)) return;
        FightsWithout[player] = 0;
        GoDown(player);
    }

    private static bool IsBigFight(RoomType room) => room is RoomType.Elite or RoomType.Boss;

    private static void GoDown(Player player) => Uses[player] = Math.Max(0, Uses[player] - 1);
}
