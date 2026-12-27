namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Relics;

/// <summary>Upgraded <see cref="WrapStar"/>. Every 3 times Kirby deals unblocked damage, remove all of his Ouch!.</summary>
public class StarWarriorShip : OuchRemovingRelic
{
    protected override int OuchRemoved => int.MaxValue;
}
