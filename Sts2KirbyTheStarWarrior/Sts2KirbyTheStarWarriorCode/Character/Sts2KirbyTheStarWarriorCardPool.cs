using BaseLib.Abstracts;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Godot;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Character;

public class Sts2KirbyTheStarWarriorCardPool : CustomCardPoolModel
{
    public override string Title => Sts2KirbyTheStarWarrior.CharacterId; //This is not a display name.

    public override string BigEnergyIconPath => "charui/big_energy_kirby.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy_kirby.png".ImagePath();


    /// <summary>Card frames.</summary>
    public override Color ShaderColor => Sts2KirbyTheStarWarrior.Color;

    //Color of small card icons
    public override Color DeckEntryCardColor => Sts2KirbyTheStarWarrior.Color;
    public override Color EnergyOutlineColor => Sts2KirbyTheStarWarrior.OutlineColor;

    public override bool IsColorless => false;
}