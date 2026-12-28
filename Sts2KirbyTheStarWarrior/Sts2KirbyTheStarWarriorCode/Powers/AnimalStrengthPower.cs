using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Strength until the end of Kirby's third turn, the one it's played in included. Each one ends separately.</summary>
public class AnimalStrengthPower : CustomTemporaryPowerModelWrapper<AnimalStrength, StrengthPower>
{
    public const int Turns = 3;

    protected override int LastForXExtraTurns => Turns - 1;
}
