using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Kirby has the Wheelie Rider ability instead of his own (<see cref="CopyAbilityState.IsRiding"/>): he takes at most 1 damage, but gets 1 Ouch! at the end of each turn. However it goes away, his own ability comes back with the Ouch! it had.</summary>
public class WheelieRiderPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    /// <summary>Set before removing it for another ability: nothing is lost then.</summary>
    public bool IsBeingReplaced { get; set; }

    public override decimal ModifyDamageCap(Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource,
        CardPlay? cardPlay) => target == Owner ? 1M : decimal.MaxValue;

    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, DamagePreviewTiming timing) =>
        target == Owner && CombatManager.Instance.IsInProgress ? Math.Min(amount, 1M) : amount;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        // Once the enemies have acted, so that it always protects at least once
        if (side == CombatSide.Enemy) await CopyAbilityCmd.GainOuch(choiceContext, Owner);
    }

    public override async Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.Player is not { } player || !CombatManager.Instance.IsInProgress) return;
        var ouch = CopyAbilityState.Ouch[player]; // Before the ride's own is removed
        await PowerCmd.Remove<OuchPower>(oldOwner);
        await AbilityCards.ChangeBack(player);
        if (CopyAbilityState.Saved(player) is { } ability)
        {
            await CopyAbilityCmd.PutOn(new ThrowingPlayerChoiceContext(), player, ability, ouch);
            if (!IsBeingReplaced) await CopyAbilityCmd.AfterLost(oldOwner); // Wheelie Rider itself
        }
        else await PowerCmd.Remove<CopyAbilityPower>(oldOwner);
    }
}
