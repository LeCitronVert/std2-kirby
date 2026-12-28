using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Cutter's: the enemy loses Strength equal to its Vulnerable for 2 (3) turns.</summary>
public class MinceMeat() : Sts2KirbyTheStarWarriorCard(2, CardType.Skill, CardRarity.Token, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Turns", 2M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<StrengthPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        var vulnerable = play.Target.GetPowerAmount<VulnerablePower>();
        if (vulnerable <= 0) return;
        var power = (MinceMeatPower)ModelDb.Power<MinceMeatPower>().ToMutable();
        power.Turns = DynamicVars["Turns"].IntValue;
        await PowerCmd.Apply(choiceContext, power, play.Target, vulnerable, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Turns"].UpgradeValueBy(1M);
}
