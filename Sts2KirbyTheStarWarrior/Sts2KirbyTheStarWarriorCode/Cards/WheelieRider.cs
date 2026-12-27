using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>(Ethereal.) Temporarily replaces the Copy Ability with Wheelie Rider: damage taken is 1, but 1 Ouch! at the end of each turn.</summary>
public class WheelieRider() : Sts2KirbyTheStarWarriorCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility, HoverTipFactory.FromPower<WheelieRiderPower>(), HoverTipFactory.FromPower<OuchPower>()];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        CopyAbilityCmd.Ride(choiceContext, Owner, this);

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
