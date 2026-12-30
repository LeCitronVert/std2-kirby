using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Beam's: the next Attack is played an additional time.</summary>
public class FlareBeam() : AbilityReplacementCard(2, CardType.Power, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<FlareBeamPower>(1M)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        BeamEffects.Charge(Owner.Creature);
        await PowerCmd.Apply<FlareBeamPower>(choiceContext, Owner.Creature, DynamicVars["FlareBeamPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
