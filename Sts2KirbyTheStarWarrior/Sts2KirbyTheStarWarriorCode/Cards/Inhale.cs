using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Ability. Innate. Inhale the frontmost enemy, adding Swallow(+) and Star Bullet(+) to the hand.</summary>
public class Inhale() : Sts2KirbyTheStarWarriorCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self), ITranscendenceCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability, CardKeyword.Innate];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KirbyHoverTips.CopyAbility,
        HoverTipFactory.FromCard<Swallow>(IsUpgraded),
        HoverTipFactory.FromCard<StarBullet>(IsUpgraded),
    ];

    protected override bool IsPlayable => CombatState == null || Enemies.Count > 0;

    public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<HypernovaInhale>();

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        InhaleCmd.Inhale<Swallow, StarBullet>(choiceContext, this, Enemies.Take(1));
}
