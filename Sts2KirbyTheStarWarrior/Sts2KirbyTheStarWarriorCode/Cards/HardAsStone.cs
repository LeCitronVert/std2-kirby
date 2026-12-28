using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Stone's: all incoming damage is reduced by 1 (2).</summary>
public class HardAsStone() : AbilityReplacementCard(1, CardType.Power, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<HardAsStonePower>(1M)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<HardAsStonePower>(choiceContext, Owner.Creature, DynamicVars[nameof(HardAsStonePower)].BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(HardAsStonePower)].UpgradeValueBy(1M);
}
