using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Boomerang attacks hit additional times.</summary>
public class SweepCutterPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Boomerang];

    public override int ModifyAttackHitCount(AttackCommand attack, int hitCount) =>
        attack.ModelSource is CardModel card && card.Owner == Owner.Player && card.Tags.Contains(KirbyCardTags.Boomerang)
            ? hitCount + Amount : hitCount;
}
