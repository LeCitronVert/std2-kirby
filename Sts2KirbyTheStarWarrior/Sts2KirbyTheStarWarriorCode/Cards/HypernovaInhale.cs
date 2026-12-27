using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Ability. Innate. Inhales ALL enemies, adding Hyper Swallow(+) and Hyper Bullet(+) to the hand. What Archaic Tooth turns Inhale into.</summary>
public class HypernovaInhale() : Sts2KirbyTheStarWarriorCard(0, CardType.Skill, CardRarity.Ancient, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability, CardKeyword.Innate];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KirbyHoverTips.CopyAbility,
        HoverTipFactory.FromCard<HyperSwallow>(IsUpgraded),
        HoverTipFactory.FromCard<HyperBullet>(IsUpgraded),
    ];

    protected override bool IsPlayable => CombatState == null || Enemies.Count > 0;

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        InhaleCmd.Inhale<HyperSwallow, HyperBullet>(choiceContext, this, Enemies);
}
