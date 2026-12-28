using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Kirby's ability and Ouch! count. They end with the fight (<see cref="OnFightEnd"/>), but are saved with the run: a potion
/// can give an ability for the next fight. In combat, the powers show them
/// (<see cref="Powers.CopyAbilityPower"/>, <see cref="Powers.OuchPower"/>) and keep them up to date.
/// </summary>
public static class CopyAbilityState
{
    private const int BaseMaxOuch = 3;

    /// <summary>How many Ouch! make him lose his ability: more with Ouchie Ouch!, until the end of the fight.</summary>
    public static int MaxOuch(Player player) => BaseMaxOuch + player.Creature.GetPowerAmount<OuchieOuchPower>();

    /// <summary>The ability's ID, empty for none.</summary>
    public static readonly SavedSpireField<Player, string> AbilityId = new(() => "", "KirbyCopyAbility");

    public static readonly SavedSpireField<Player, int> Ouch = new(() => 0, "KirbyOuch");

    /// <summary>Bubble Stash's ability, empty for none. Unlike his ability, it's kept between fights, and gives nothing at their end.</summary>
    public static readonly SavedSpireField<Player, string> BankedId = new(() => "", "KirbyBankedAbility");

    public static readonly SavedSpireField<Player, int> BankedOuch = new(() => 0, "KirbyBankedOuch");

    /// <summary>The ability he ended the last fight with, for its card reward. Saved, as the run can be continued on its rewards.</summary>
    private static readonly SavedSpireField<Player, string> RewardId = new(() => "", "KirbyRewardAbility");

    public static CopyAbility? ForReward(Player player) => CopyAbilities.Get(RewardId[player]);

    /// <summary>The ability isn't kept: only its card reward is still to come.</summary>
    public static void OnFightEnd(Player player)
    {
        RewardId[player] = AbilityId[player];
        AbilityId[player] = "";
        Ouch[player] = 0;
    }

    public static CopyAbility? Banked(Player player) => CopyAbilities.Get(BankedId[player]);

    /// <summary>The ability he has right now: Wheelie Rider takes the place of the saved one while he rides.</summary>
    public static CopyAbility? Ability(Player player) => IsRiding(player) ? CopyAbilities.WheelieRider : Saved(player);

    /// <summary>The ability itself, even while he rides.</summary>
    public static CopyAbility? Saved(Player player) => CopyAbilities.Get(AbilityId[player]);

    /// <summary>On Wheelie Rider: the saved ability and Ouch! are left as they were, to come back afterwards.</summary>
    public static bool IsRiding(Player player) => player.Creature.HasPower<WheelieRiderPower>();
}
