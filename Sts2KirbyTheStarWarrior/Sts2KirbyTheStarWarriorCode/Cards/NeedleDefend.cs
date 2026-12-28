using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Needle's: gain 6 (8) Block, and 3 more with at least 5 Thorns.</summary>
public class NeedleDefend() : Sts2KirbyTheStarWarriorCard(1, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    private const int ThornsNeeded = 5;

    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(6M),
        new CalculationExtraVar(3M),
        new CalculatedBlockVar(ValueProp.Move)
            .WithMultiplier((card, _) => card.Owner.Creature.GetPowerAmount<ThornsPower>() >= ThornsNeeded ? 1 : 0),
    ];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<ThornsPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.CalculatedBlock.Calculate(Owner.Creature),
            DynamicVars.CalculatedBlock.Props, play);

    protected override void OnUpgrade() => DynamicVars.CalculationBase.UpgradeValueBy(2M);
}
