using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Animal's: deal 1 damage, and 14 (17) more with at least 5 Strength.</summary>
public class Scratch() : Sts2KirbyTheStarWarriorCard(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    private const int StrengthNeeded = 5;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(1M),
        new ExtraDamageVar(14M),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => IsStrongEnough(card) ? 1M : 0M),
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];
    protected override bool ShouldGlowGoldInternal => IsStrongEnough(this);

    private static bool IsStrongEnough(CardModel card) => card.Owner.Creature.GetPowerAmount<StrengthPower>() >= StrengthNeeded;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).Targeting(play.Target)
            .BeforeDamage(() => AnimalClaws.Swipe(play.Target))
            .WithHitFx(null, null, "slash_attack.mp3").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.ExtraDamage.UpgradeValueBy(3M);
}
