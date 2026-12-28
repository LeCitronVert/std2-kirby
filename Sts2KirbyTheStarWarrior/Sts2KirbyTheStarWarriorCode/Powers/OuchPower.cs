using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>At <see cref="CopyAbilityState.MaxOuch"/>, Kirby loses his ability. Given by <see cref="CopyAbilityPower"/>.</summary>
public class OuchPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override string CustomPackedIconPath => "ui/ouch.png".ImagePath();
    public override string CustomBigIconPath => "ui/ouch.png".ImagePath();

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (power != this || Owner.Player is not { } player) return;
        if (!CopyAbilityState.IsRiding(player)) CopyAbilityState.Ouch[player] = Amount;
        if (Amount >= CopyAbilityState.MaxOuch(player)) await CopyAbilityCmd.Lose(player);
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        if (oldOwner.Player is { } player && CombatManager.Instance.IsInProgress && !CopyAbilityState.IsRiding(player))
            CopyAbilityState.Ouch[player] = 0;
        return Task.CompletedTask;
    }
}
