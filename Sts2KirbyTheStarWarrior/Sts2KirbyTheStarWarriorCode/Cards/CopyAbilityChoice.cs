using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Character;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>A Copy Ability to pick on a choice screen (<see cref="CopyAbilityCmd.Choose"/>). Never in a pile or the compendium.</summary>
[Pool(typeof(Sts2KirbyTheStarWarriorCardPool))]
public class CopyAbilityChoice() : CustomCardModel(-1, CardType.Skill, CardRarity.Token, TargetType.None, showInCardLibrary: false)
{
    public CopyAbility Ability { get; set; } = CopyAbilities.Copy;

    public override string Title => Ability.Name;
    public override string CustomPortraitPath => Ability.CardArtPath;
    public override string PortraitPath => Ability.CardArtPath;
    public override string BetaPortraitPath => Ability.CardArtPath;
    public override bool CanBeGeneratedInCombat => false;
    protected override bool IsPlayable => false;
}
