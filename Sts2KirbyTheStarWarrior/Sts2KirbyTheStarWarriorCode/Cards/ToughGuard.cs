using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Gain 4 (5) Block, and 3 (4) more for each Ouch!.</summary>
public class ToughGuard() : Sts2KirbyTheStarWarriorCard(0, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override bool GainsBlock => true;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<OuchPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(4M),
        new CalculationExtraVar(3M),
        new CalculatedBlockVar(ValueProp.Move)
            .WithMultiplier((card, _) => card.Owner.Creature.GetPowerAmount<OuchPower>()),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(Owner.Creature),
            DynamicVars.CalculatedBlock.Props, play);

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(1M);
        DynamicVars.CalculationExtra.UpgradeValueBy(1M);
    }
}
