using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Deal 10 (14) Spitting damage. May discard the Copy Ability to apply 2 (3) Vulnerable.</summary>
public class ReturnToSender() : Sts2KirbyTheStarWarriorCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [KirbyCardTags.Spitting];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(10M, ValueProp.Move), new PowerVar<VulnerablePower>(2M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [KirbyHoverTips.Spitting, KirbyHoverTips.CopyAbility, HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target)
            .WithAttackerAnim("Spit", 0.1f).WithHitFx("vfx/vfx_attack_blunt").Execute(choiceContext);
        // Nothing to ask about an enemy that's gone
        if (play.Target.IsDead || CopyAbilityState.Ability(Owner) is not { } ability || CombatState is not { } combatState) return;

        var choice = combatState.CreateCard<DiscardAbilityChoice>(Owner);
        choice.Ability = ability;
        if (await CardSelectCmd.FromChooseACardScreen(choiceContext, [choice], Owner, canSkip: true) == null) return;
        await CopyAbilityCmd.Lose(Owner);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, play.Target, DynamicVars.Vulnerable.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4M);
        DynamicVars.Vulnerable.UpgradeValueBy(1M);
    }
}
