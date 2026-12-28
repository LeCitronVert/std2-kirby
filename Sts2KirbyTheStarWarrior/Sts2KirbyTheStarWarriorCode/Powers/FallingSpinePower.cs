using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Strength lost until the end of the enemy's turn.</summary>
public class FallingSpinePower : CustomTemporaryPowerModelWrapper<FallingSpine, StrengthPower>
{
    protected override bool InvertInternalPowerAmount => true;
}
