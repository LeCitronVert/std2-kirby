using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Cutter's: the next Attack hits 2 (4) additional times.</summary>
public class RevvUp() : Sts2KirbyTheStarWarriorCard(2, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RevvUpPower>(2M)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<RevvUpPower>(choiceContext, Owner.Creature, DynamicVars[nameof(RevvUpPower)].BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars[nameof(RevvUpPower)].UpgradeValueBy(2M);
}
