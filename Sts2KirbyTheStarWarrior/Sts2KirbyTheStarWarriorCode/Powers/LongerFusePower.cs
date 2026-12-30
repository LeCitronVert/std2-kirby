using MegaCrit.Sts2.Core.Entities.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>The bombs its owner gets take that many more turns to explode. Read by <see cref="BombPower"/>.</summary>
public class LongerFusePower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
