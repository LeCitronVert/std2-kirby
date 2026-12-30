using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>"(ability) Ability Star": gain that Copy Ability, and reset Ouch!. Only sold by the shop
/// (<see cref="ShopAbilityStars"/>), or given at the end of a fight with that ability.</summary>
public abstract class AbilityStarPotion(CopyAbility ability) : CopyAbilityPotion
{
    public CopyAbility Ability { get; } = ability;

    /// <summary>The game never rolls this rarity.</summary>
    public override PotionRarity Rarity => PotionRarity.Event;
    public override bool CanBeGeneratedInCombat => false;

    public override string CustomPackedImagePath => Ability.IconPath;
    public override string CustomLargeImagePath => Ability.BigIconPath;

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target) =>
        CopyAbilityCmd.GainAndReset(choiceContext, Owner, Ability);
}
