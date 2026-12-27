using BaseLib.Abstracts;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Godot;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Character;

public class Sts2KirbyTheStarWarriorPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Sts2KirbyTheStarWarrior.Color;


    public override string BigEnergyIconPath => "charui/big_energy_kirby.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy_kirby.png".ImagePath();
}