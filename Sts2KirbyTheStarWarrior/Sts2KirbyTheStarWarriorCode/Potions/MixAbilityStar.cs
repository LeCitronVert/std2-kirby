using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>Choose 1 of 3 random Copy Abilities to gain, and reset Ouch!.</summary>
public class MixAbilityStar : CopyAbilityPotion
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;

    public override string CustomPackedImagePath => "abilities/mix.png".ImagePath();
    public override string CustomLargeImagePath => "abilities/big/mix.png".ImagePath();

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (await CopyAbilityCmd.Choose(choiceContext, Owner, CopyAbilities.RandomChoices(Owner, 3)) is { } ability)
            await CopyAbilityCmd.GainAndReset(choiceContext, Owner, ability);
    }
}
