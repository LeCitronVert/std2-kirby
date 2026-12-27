namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// What a Copy Ability has a replacement for (the rows of the sheet tabs "Copy Ability: (name)"). Every Ability card
/// belongs to one: see <see cref="AbilitySlots.Of"/>.
/// </summary>
public enum AbilitySlot
{
    Strike,
    Defend,
    Inhale,
    /// <summary>Inhale's Ancient version.</summary>
    HypernovaInhale,
    /// <summary>The card of that name.</summary>
    AbilityAttack,
    /// <summary>The card of that name.</summary>
    AbilitySkill,
    /// <summary>The card of that name.</summary>
    AbilityPower,
    /// <summary>Every other Attack.</summary>
    OtherAttack,
    /// <summary>Every other Skill.</summary>
    OtherSkill,
    /// <summary>Every other Power.</summary>
    OtherPower,
}
