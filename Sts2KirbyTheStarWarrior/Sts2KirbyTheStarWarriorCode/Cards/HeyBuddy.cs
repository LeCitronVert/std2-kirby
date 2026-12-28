using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Multiplayer. Ability. Inhale an ally, adding Copy Buddy(+) and Buddy Bullet(+) to the hand. Exhaust.</summary>
public class HeyBuddy() : Sts2KirbyTheStarWarriorCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability, CardKeyword.Exhaust];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KirbyHoverTips.CopyAbility,
        HoverTipFactory.FromCard<CopyBuddy>(IsUpgraded),
        HoverTipFactory.FromCard<BuddyBullet>(IsUpgraded),
    ];

    /// <summary>Not from another Kirby's mouth.</summary>
    protected override bool IsPlayable => CombatState == null || !Owner.Creature.HasPower<InhaledPower>();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        // Another Kirby may have been faster
        if (play.Target.Player == null || play.Target == Owner.Creature || play.Target.HasPower<InhaledPower>()) return;
        await InhaleCmd.Inhale<CopyBuddy, BuddyBullet>(choiceContext, this, [play.Target]);
    }
}
