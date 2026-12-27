using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

public static class AbilitySlots
{
    /// <summary>The slot of one of Kirby's Ability cards. New ones need nothing here: they go by their type.</summary>
    public static AbilitySlot Of(CardModel card) => card switch
    {
        StrikeKirby => AbilitySlot.Strike,
        DefendKirby => AbilitySlot.Defend,
        Inhale => AbilitySlot.Inhale,
        HypernovaInhale => AbilitySlot.HypernovaInhale,
        AbilityAttack => AbilitySlot.AbilityAttack,
        AbilitySkill => AbilitySlot.AbilitySkill,
        AbilityPower => AbilitySlot.AbilityPower,
        { Type: CardType.Attack } => AbilitySlot.OtherAttack,
        { Type: CardType.Power } => AbilitySlot.OtherPower,
        _ => AbilitySlot.OtherSkill,
    };
}
