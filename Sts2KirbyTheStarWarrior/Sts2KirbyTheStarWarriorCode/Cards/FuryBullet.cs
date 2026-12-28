using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Play 1 Air Bullet(+) for each Ouch!.</summary>
public class FuryBullet() : Sts2KirbyTheStarWarriorCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    private const string Bullets = "Bullets";

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<AirBullet>(IsUpgraded), HoverTipFactory.FromPower<OuchPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0M),
        new CalculationExtraVar(1M),
        new CalculatedVar(Bullets).WithMultiplier((card, _) => card.Owner.Creature.GetPowerAmount<OuchPower>()),
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        AirBulletCmd.Play(choiceContext, Owner, Owner.Creature.GetPowerAmount<OuchPower>(), IsUpgraded);
}
