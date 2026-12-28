using MegaCrit.Sts2.Core.Entities.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Does nothing by itself: added to Paint Blast's damage (<see cref="PaintBlast"/>).</summary>
public class PaintChargePower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
