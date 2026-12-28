using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>Choose any Copy Ability to gain, characters' included, and reset Ouch!.</summary>
public class CopyAbilityEssence : CopyAbilityPotion
{
    public override PotionRarity Rarity => PotionRarity.Rare;

    // No art yet
    public override string CustomPackedImagePath => CopyAbilities.Copy.IconPath;
    public override string CustomLargeImagePath => CopyAbilities.Copy.BigIconPath;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (await CopyAbilityCmd.Choose(choiceContext, Owner, CopyAbilities.Obtainable.ToList()) is { } ability)
            await CopyAbilityCmd.GainAndReset(choiceContext, Owner, ability);
    }
}
