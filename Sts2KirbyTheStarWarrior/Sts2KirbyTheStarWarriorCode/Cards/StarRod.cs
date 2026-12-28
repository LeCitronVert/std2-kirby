using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Unblocked Spitting damage inflicts 3 random debuffs (<see cref="StarRodPower"/>). Costs 1 less upgraded.</summary>
public class StarRod() : Sts2KirbyTheStarWarriorCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KirbyHoverTips.Spitting,
        HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<DebilitatePower>(), HoverTipFactory.FromPower<PoisonPower>(),
        HoverTipFactory.FromPower<DoomPower>(), HoverTipFactory.FromPower<DemisePower>(),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<StarRodPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
