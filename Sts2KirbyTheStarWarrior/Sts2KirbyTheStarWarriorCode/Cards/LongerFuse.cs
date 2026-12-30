using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Bomb's: the Bombs Kirby gains from now on take 1 (2) more turns to explode.</summary>
public class LongerFuse() : AbilityReplacementCard(1, CardType.Power, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<LongerFusePower>(1M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Bomb, HoverTipFactory.FromPower<BurntPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<LongerFusePower>(choiceContext, Owner.Creature, DynamicVars["LongerFusePower"].BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["LongerFusePower"].UpgradeValueBy(1M);
}
