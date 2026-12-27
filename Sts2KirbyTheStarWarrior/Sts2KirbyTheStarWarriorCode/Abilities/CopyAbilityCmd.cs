using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Gaining, choosing and losing abilities, and removing Ouch!. What losing one does is
/// <see cref="CopyAbilityPower.AfterRemoved"/>.
/// </summary>
public static class CopyAbilityCmd
{
    /// <summary>
    /// Gives the ability. Replacing another one isn't losing it: Ouch! stays. With Power Combo, Ouch! is reset instead,
    /// and the previous ability keeps the cards the new one doesn't take.
    /// </summary>
    public static async Task Gain(PlayerChoiceContext choiceContext, Player player, CopyAbility ability)
    {
        var kirby = player.Creature;
        var combo = kirby.GetPower<PowerComboPower>();
        if (kirby.GetPower<WheelieRiderPower>() is { } ride)
        {
            // Gets off, straight into the new ability
            CopyAbilityState.AbilityId[player] = ability.Id;
            if (combo != null) CopyAbilityState.Ouch[player] = 0;
            await PowerCmd.Remove(ride);
            return;
        }

        if (combo != null) await PowerCmd.Remove<OuchPower>(kirby);
        if (CopyAbilityState.AbilityId[player] == ability.Id) return;
        if (combo != null) combo.OtherAbility = CopyAbilityState.Saved(player);
        else await AbilityCards.ChangeBack(player);

        CopyAbilityState.AbilityId[player] = ability.Id;
        await Show(choiceContext, player);
        await AbilityCards.ChangeInto(player, ability);
    }

    /// <summary>
    /// Wheelie Rider takes the ability's place (<see cref="WheelieRiderPower"/>), with its own Ouch! count. Already
    /// riding: starts the count again.
    /// </summary>
    public static async Task Ride(PlayerChoiceContext choiceContext, Player player, CardModel card)
    {
        var kirby = player.Creature;
        var wasRiding = CopyAbilityState.IsRiding(player);
        await PowerCmd.Apply<WheelieRiderPower>(choiceContext, kirby, 1, kirby, card);
        if (!CopyAbilityState.IsRiding(player)) return;
        await PowerCmd.Remove<OuchPower>(kirby);
        if (wasRiding) return;

        if (kirby.GetPower<PowerComboPower>() is { } combo) combo.OtherAbility = null;
        await AbilityCards.ChangeBack(player);
        await Show(choiceContext, player);
        await AbilityCards.ChangeInto(player, CopyAbilities.WheelieRider);
    }

    /// <summary>Loses the ability he has right now: getting off Wheelie Rider brings back the previous one.</summary>
    public static async Task Lose(Player player)
    {
        if (CopyAbilityState.IsRiding(player)) await PowerCmd.Remove<WheelieRiderPower>(player.Creature);
        else await PowerCmd.Remove<CopyAbilityPower>(player.Creature);
    }

    /// <summary>
    /// Start of a fight: brings back the ability and the Ouch! Kirby had at the end of the previous one. Without an
    /// ability, the cards that wait for one leave the fight.
    /// </summary>
    public static async Task Restore(PlayerChoiceContext choiceContext, Player player)
    {
        if (CopyAbilityState.Saved(player) is not { } ability)
        {
            await AbilityCards.SitOut(player);
            return;
        }
        await PutOn(choiceContext, player, ability, CopyAbilityState.Ouch[player]);
    }

    /// <summary>Shows the ability and its Ouch!, and changes the cards.</summary>
    public static async Task PutOn(PlayerChoiceContext choiceContext, Player player, CopyAbility ability, int ouch)
    {
        await Show(choiceContext, player);
        if (ouch > 0) await PowerCmd.Apply<OuchPower>(choiceContext, player.Creature, ouch, null, null, silent: true);
        await AbilityCards.ChangeInto(player, ability);
    }

    /// <summary>The power that shows the ability, made again so that its name and icon are the current ones.</summary>
    private static async Task Show(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature.GetPower<CopyAbilityPower>() is { } previous)
        {
            previous.IsBeingReplaced = true;
            await PowerCmd.Remove(previous);
        }
        await PowerCmd.Apply<CopyAbilityPower>(choiceContext, player.Creature, 1, player.Creature, null);
    }

    /// <summary>Lets the player pick one of the abilities, shown as cards. Null if there are none.</summary>
    public static async Task<CopyAbility?> Choose(PlayerChoiceContext choiceContext, Player player,
        IReadOnlyList<CopyAbility> abilities)
    {
        if (abilities.Count <= 1) return abilities.FirstOrDefault();
        var cards = abilities.Select(ability =>
        {
            var card = player.Creature.CombatState!.CreateCard<CopyAbilityChoice>(player);
            card.Ability = ability;
            return (CardModel)card;
        }).ToList();
        // That screen only has room for 3
        if (cards.Count <= 3)
            return (await CardSelectCmd.FromChooseACardScreen(choiceContext, cards, player) as CopyAbilityChoice)?.Ability;
        var prompt = new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-CHOOSE_ABILITY.title");
        var picked = await CardSelectCmd.FromSimpleGrid(choiceContext, cards, player, new CardSelectorPrefs(prompt, 1));
        return (picked.FirstOrDefault() as CopyAbilityChoice)?.Ability;
    }

    public static async Task RemoveOuch(PlayerChoiceContext choiceContext, Player player, int amount)
    {
        if (player.Creature.GetPower<OuchPower>() is not { } ouch || amount <= 0) return;
        await PowerCmd.ModifyAmount(choiceContext, ouch, -Math.Min(amount, ouch.Amount), player.Creature, null);
    }
}
