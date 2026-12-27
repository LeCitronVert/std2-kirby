using MegaCrit.Sts2.Core.Models;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Relics;

/// <summary>Starter relic. Every 3 times Kirby deals unblocked damage, remove 1 Ouch!.</summary>
public class WrapStar : OuchRemovingRelic
{
    protected override int OuchRemoved => 1;

    public override RelicModel GetUpgradeReplacement() => ModelDb.Relic<StarWarriorShip>();
}
