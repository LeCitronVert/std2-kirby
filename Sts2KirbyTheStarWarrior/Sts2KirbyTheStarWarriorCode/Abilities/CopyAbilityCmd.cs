using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>Gaining an ability, and removing Ouch!. Losing the ability is <see cref="CopyAbilityPower.AfterRemoved"/>.</summary>
public static class CopyAbilityCmd
{
    /// <summary>Gives the ability. Replacing another one isn't losing it: Ouch! stays.</summary>
    public static async Task Gain(PlayerChoiceContext choiceContext, Player player, CopyAbility ability)
    {
        if (CopyAbilityState.AbilityId[player] == ability.Id) return;

        if (player.Creature.GetPower<CopyAbilityPower>() is { } previous)
        {
            previous.IsBeingReplaced = true;
            await PowerCmd.Remove(previous);
            await AbilityCards.ChangeBack(player);
        }
        CopyAbilityState.AbilityId[player] = ability.Id;
        await PowerCmd.Apply<CopyAbilityPower>(choiceContext, player.Creature, 1, player.Creature, null);
        await AbilityCards.ChangeInto(player, ability);
    }

    /// <summary>Start of a fight: brings back the ability and the Ouch! Kirby had at the end of the previous one.</summary>
    public static async Task Restore(PlayerChoiceContext choiceContext, Player player)
    {
        if (CopyAbilityState.Ability(player) is not { } ability) return;
        var ouch = CopyAbilityState.Ouch[player];
        await PowerCmd.Apply<CopyAbilityPower>(choiceContext, player.Creature, 1, player.Creature, null);
        if (ouch > 0) await PowerCmd.Apply<OuchPower>(choiceContext, player.Creature, ouch, null, null, silent: true);
        await AbilityCards.ChangeInto(player, ability);
    }

    public static async Task RemoveOuch(PlayerChoiceContext choiceContext, Player player, int amount)
    {
        if (player.Creature.GetPower<OuchPower>() is not { } ouch || amount <= 0) return;
        await PowerCmd.ModifyAmount(choiceContext, ouch, -Math.Min(amount, ouch.Amount), player.Creature, null);
    }
}
