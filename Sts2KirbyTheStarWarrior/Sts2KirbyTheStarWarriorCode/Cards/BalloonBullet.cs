using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Play 1 Air Bullet(+) for each living enemy.</summary>
public class BalloonBullet() : Sts2KirbyTheStarWarriorCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    private const string Bullets = "Bullets";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<AirBullet>(IsUpgraded)];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0M),
        new CalculationExtraVar(1M),
        new CalculatedVar(Bullets).WithMultiplier((card, _) => LivingEnemies(card)),
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        AirBulletCmd.Play(choiceContext, Owner, LivingEnemies(this), IsUpgraded);

    /// <summary>The inhaled ones too.</summary>
    private static int LivingEnemies(CardModel card) => card.CombatState?.Enemies.Count(e => e.IsAlive) ?? 0;
}
