using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Kirby can have 2 abilities: the new one takes a random half of his Ability cards (<see cref="AbilityCards.ChangeInto"/>), the previous one keeps what it had left. Only the new one carries over after the fight.</summary>
public class PowerComboPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    /// <summary>The previous ability, named in the title.</summary>
    public CopyAbility? OtherAbility { get; set; }

    public override LocString Title
    {
        get
        {
            if (!IsMutable || OtherAbility == null) return base.Title;
            var title = new LocString("powers", Id.Entry + ".titleWithAbility");
            title.Add("Ability", OtherAbility.Name);
            return title;
        }
    }
}
