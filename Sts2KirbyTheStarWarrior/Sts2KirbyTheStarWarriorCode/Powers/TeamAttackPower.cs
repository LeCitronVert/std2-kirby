using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>At the end of its owner's turn, deals that much Spitting damage to ALL enemies.</summary>
public class TeamAttackPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>The last Team Attack played: the attack comes from it.</summary>
    private CardModel? _card;

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (power == this && cardSource is TeamAttack) _card = cardSource;
        return Task.CompletedTask;
    }

    /// <summary>After <see cref="InhaledPower"/> let go of the enemies.</summary>
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        var (damage, card, combatState) = (Amount, _card, CombatState);
        await PowerCmd.Remove(this);
        if (card == null) return;
        await DamageCmd.Attack(damage).FromCard(card, null).TargetingAllOpponents(combatState)
            .WithHitFx("vfx/vfx_attack_blunt").SpawningHitVfxOnEachCreature().Execute(choiceContext);
    }
}
