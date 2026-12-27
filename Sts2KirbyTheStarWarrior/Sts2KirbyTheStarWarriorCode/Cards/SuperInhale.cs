using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Ability. Inhales ALL enemies, adding Mix(+) and Blaster Bullet(+) to the hand.</summary>
public class SuperInhale() : Sts2KirbyTheStarWarriorCard(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KirbyHoverTips.CopyAbility,
        HoverTipFactory.FromCard<Mix>(IsUpgraded),
        HoverTipFactory.FromCard<BlasterBullet>(IsUpgraded),
    ];

    protected override bool IsPlayable => CombatState == null || Enemies.Count > 0;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        InhaleCmd.Inhale<Mix, BlasterBullet>(choiceContext, this, Enemies);
}
