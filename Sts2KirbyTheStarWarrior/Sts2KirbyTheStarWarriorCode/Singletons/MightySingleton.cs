using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Singletons;

/// <summary>Mighty: each hit deals additional damage equal to the Strength and Vigor, on top of what these already add.</summary>
public class MightySingleton() : CustomSingletonModel(HookType.Combat)
{
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer == null || cardSource == null || !props.IsPoweredAttack()) return 0M;
        if (!cardSource.Keywords.Contains(KirbyKeywords.Mighty) || dealer != cardSource.Owner.Creature) return 0M;
        // Negative Strength isn't additional damage
        return Math.Max(dealer.GetPowerAmount<StrengthPower>(), 0) + dealer.GetPowerAmount<VigorPower>();
    }
}
