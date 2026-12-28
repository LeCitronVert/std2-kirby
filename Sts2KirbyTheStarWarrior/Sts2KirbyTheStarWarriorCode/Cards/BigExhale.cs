using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Play every Air Bullet in the Exhaust Pile (upgrading them), each on the frontmost enemy at that moment.</summary>
public class BigExhale() : Sts2KirbyTheStarWarriorCard(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    private const string Bullets = "Bullets";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<AirBullet>(IsUpgraded)];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0M),
        new CalculationExtraVar(1M),
        new CalculatedVar(Bullets).WithMultiplier((card, _) => PileType.Exhaust.GetPile(card.Owner).Cards.Count(c => c is AirBullet)),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var bullets = PileType.Exhaust.GetPile(Owner).Cards.Where(c => c is AirBullet).ToList();
        foreach (var bullet in bullets)
        {
            if (IsUpgraded) CardCmd.Upgrade(bullet, CardPreviewStyle.None);
            // Like Knife Trap: only the first one is shown leaving the pile
            await CardCmd.AutoPlay(choiceContext, bullet, null, skipCardPileVisuals: bullet != bullets[0]);
        }
    }
}
