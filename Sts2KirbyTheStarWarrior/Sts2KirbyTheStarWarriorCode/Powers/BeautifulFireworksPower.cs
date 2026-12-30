using MegaCrit.Sts2.Core.Entities.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>The bombs its owner gave, to himself too, explode for double damage. Read by <see cref="BombPower"/>.</summary>
public class BeautifulFireworksPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}
