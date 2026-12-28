using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Friends;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Singletons;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Only with a Copy Ability. Discard it: another Kirby comes with it (<see cref="FriendPower"/>). Then sits out the next 5 (3)
/// fights.
/// </summary>
public class CallFriend() : Sts2KirbyTheStarWarriorCard(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    /// <summary>On the deck's card: how many more fights it sits out. Counted down by <see cref="CallFriendSingleton"/>.</summary>
    public static readonly SavedSpireField<CallFriend, int> FightsLeft = new(() => 0, "KirbyFightsLeft");

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Fights", 5M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility];
    protected override bool IsPlayable => CombatState == null || CopyAbilityState.Ability(Owner) != null;

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        description.Add("IsResting", FightsLeft[this] > 0);
        description.Add("FightsLeft", FightsLeft[this]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (DeckVersion is CallFriend card) FightsLeft[card] = DynamicVars["Fights"].IntValue;
        if (CopyAbilityState.Ability(Owner) is not { } ability) return;
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CopyAbilityCmd.Lose(Owner);
        await FriendCmd.Summon(choiceContext, Owner, ability, this);
    }

    protected override void OnUpgrade() => DynamicVars["Fights"].UpgradeValueBy(-2M);
}
