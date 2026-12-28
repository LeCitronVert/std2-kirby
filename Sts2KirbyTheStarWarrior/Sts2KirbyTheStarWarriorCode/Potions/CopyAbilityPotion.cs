using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>A potion that gives a Copy Ability and resets Ouch!. Outside of a fight, he has it for the next one.</summary>
public abstract class CopyAbilityPotion : Sts2KirbyTheStarWarriorPotion
{
    public override PotionUsage Usage => PotionUsage.AnyTime;
    public override TargetType TargetType => TargetType.Self;
    public override bool PassesCustomUsabilityCheck => CopyAbilityCmd.CanGain(Owner);
    public override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility, HoverTipFactory.FromPower<OuchPower>()];

    public override string CustomPackedOutlinePath => "potions/ability_star_outline.png".ImagePath();
}
