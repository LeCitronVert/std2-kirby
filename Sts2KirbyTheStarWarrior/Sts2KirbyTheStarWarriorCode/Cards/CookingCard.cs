using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Cook's: deal damage to ALL enemies and heal, both equal to the cards played since this one is in the fight. Then discard
/// the Copy Ability. Exhaust. Upgraded: Retain.
/// </summary>
public abstract class CookingCard() : AbilityReplacementCard(3, CardType.Attack, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility];

    /// <summary>The Heal value is the count of cards played: only the damage is raised by Strength and the like.</summary>
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0M),
        new ExtraDamageVar(1M),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => card.DynamicVars.Heal.BaseValue),
        new HealVar(0M),
    ];

    // Only the fight's cards get this, so the count starts again in every fight
    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == Owner) DynamicVars.Heal.BaseValue += 1M;
        return Task.CompletedTask;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        var heal = DynamicVars.Heal.IntValue;
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).TargetingAllOpponents(combatState)
            .BeforeDamage(() => CookingPot.Cook(Enemies)).WithHitFx(null, null, "blunt_attack.mp3").Execute(choiceContext);
        if (heal > 0)
        {
            await CreatureCmd.Heal(Owner.Creature, heal);
            await AfterCooked(heal);
        }
        await CopyAbilityCmd.Lose(Owner); // Without an ability (the card can be kept in the deck), it does nothing
    }

    protected virtual Task AfterCooked(int heal) => Task.CompletedTask;

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
