using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Strength lost for some of the enemy's turns.</summary>
public class MinceMeatPower : CustomTemporaryPowerModelWrapper<MinceMeat, StrengthPower>
{
    /// <summary>Set before applying it.</summary>
    public int Turns { get; set; } = 2;

    protected override bool InvertInternalPowerAmount => true;
    protected override int LastForXExtraTurns => Turns - 1;
}
