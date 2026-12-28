using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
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
    /// <summary>Not with Friend of Darkness, until the end of the fight.</summary>
    public static bool CanGain(Player player) => !player.Creature.HasPower<FriendOfDarknessPower>();

    /// <summary>
    /// Gives the ability. Replacing another one isn't losing it: Ouch! stays. With Power Combo, Ouch! is reset instead,
    /// and the previous ability keeps the cards the new one doesn't take.
    /// </summary>
    public static async Task Gain(PlayerChoiceContext choiceContext, Player player, CopyAbility ability)
    {
        if (!CanGain(player)) return;
        var kirby = player.Creature;
        var combo = kirby.GetPower<PowerComboPower>();
        if (kirby.GetPower<WheelieRiderPower>() is { } ride)
        {
            // Gets off, straight into the new ability
            CopyAbilityState.AbilityId[player] = ability.Id;
            if (combo != null) CopyAbilityState.Ouch[player] = 0;
            ride.IsBeingReplaced = true;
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

    /// <summary>The potions: gives the ability and resets Ouch!. Also outside of a fight, where only the saved state changes.</summary>
    public static async Task GainAndReset(PlayerChoiceContext choiceContext, Player player, CopyAbility ability)
    {
        if (!CombatManager.Instance.IsInProgress)
        {
            CopyAbilityState.AbilityId[player] = ability.Id;
            CopyAbilityState.Ouch[player] = 0;
            return;
        }
        if (!CanGain(player)) return;
        await PowerCmd.Remove<OuchPower>(player.Creature);
        CopyAbilityState.Ouch[player] = 0; // On Wheelie Rider, the power was only the ride's count
        await Gain(choiceContext, player, ability);
    }

    /// <summary>Bubble Stash needs something to bank or to take out. Wheelie Rider can't be banked.</summary>
    public static bool CanSwapBanked(Player player) =>
        CanGain(player) && !CopyAbilityState.IsRiding(player)
        && (CopyAbilityState.Saved(player) != null || CopyAbilityState.Banked(player) != null);

    /// <summary>Swaps the ability and its Ouch! with the banked ones. Either can be missing. Banking isn't losing.</summary>
    public static async Task SwapBanked(PlayerChoiceContext choiceContext, Player player)
    {
        if (!CanSwapBanked(player)) return;
        var kirby = player.Creature;
        var (taken, takenOuch) = (CopyAbilityState.Banked(player), CopyAbilityState.BankedOuch[player]);
        CopyAbilityState.BankedId[player] = CopyAbilityState.Saved(player)?.Id ?? "";
        CopyAbilityState.BankedOuch[player] = CopyAbilityState.Ouch[player];

        if (kirby.GetPower<PowerComboPower>() is { } combo) combo.OtherAbility = null;
        CopyAbilityState.AbilityId[player] = taken?.Id ?? "";
        await PowerCmd.Remove<OuchPower>(kirby);
        await AbilityCards.ChangeBack(player);
        if (taken != null)
        {
            // What Ouchie Ouch! allowed when it was banked mustn't cost him the ability right away
            await PutOn(choiceContext, player, taken, Math.Min(takenOuch, CopyAbilityState.MaxOuch(player) - 1));
            return;
        }
        if (kirby.GetPower<CopyAbilityPower>() is { } shown)
        {
            shown.IsBeingReplaced = true;
            await PowerCmd.Remove(shown);
        }
        await AbilityGauges.Update(player);
    }

    /// <summary>1 Ouch!, unless Guard prevents it. Twice as much for each A ... Little... Nap...</summary>
    public static async Task GainOuch(PlayerChoiceContext choiceContext, Creature kirby)
    {
        if (kirby.GetPower<GuardPower>() is { } guard)
        {
            await PowerCmd.Decrement(guard);
            return;
        }
        await PowerCmd.Apply<OuchPower>(choiceContext, kirby, 1 << kirby.GetPowerAmount<NapPower>(), null, null);
    }

    /// <summary>An ability was lost or discarded, not just replaced or banked.</summary>
    public static async Task AfterLost(Creature kirby)
    {
        foreach (var power in kirby.Powers.OfType<EasyComeEasyGoPower>().ToList()) await power.OnAbilityLost();
    }

    /// <summary>
    /// Wheelie Rider takes the ability's place (<see cref="WheelieRiderPower"/>), with its own Ouch! count. Already
    /// riding: starts the count again.
    /// </summary>
    public static async Task Ride(PlayerChoiceContext choiceContext, Player player, CardModel card)
    {
        if (!CanGain(player)) return;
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
    /// Start of a fight: puts on the ability that he gained since the previous one, if any. Without an ability,
    /// the cards that wait for one leave the fight.
    /// </summary>
    public static async Task Restore(PlayerChoiceContext choiceContext, Player player)
    {
        if (CopyAbilityState.Saved(player) is not { } ability)
        {
            await AbilityCards.SitOut(player);
            return;
        }
        // Ouchie Ouch! only lasts a fight: what it allowed above the normal maximum mustn't cost him the ability right away
        var ouch = Math.Min(CopyAbilityState.Ouch[player], CopyAbilityState.MaxOuch(player) - 1);
        await PutOn(choiceContext, player, ability, ouch);
        await AbilityCards.SitOut(player); // The waiting cards that this ability leaves unchanged can't be played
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

    /// <summary>Lets the player pick one of the abilities, shown as cards. Null if there are none, or if he can't have any.</summary>
    public static async Task<CopyAbility?> Choose(PlayerChoiceContext choiceContext, Player player,
        IReadOnlyList<CopyAbility> abilities)
    {
        if (!CanGain(player)) return null;
        if (abilities.Count <= 1) return abilities.FirstOrDefault();
        var combatState = CombatManager.Instance.IsInProgress ? player.Creature.CombatState : null;
        var cards = abilities.Select(ability =>
        {
            var card = combatState?.CreateCard<CopyAbilityChoice>(player)
                       ?? player.RunState.CreateCard<CopyAbilityChoice>(player);
            card.Ability = ability;
            return (CardModel)card;
        }).ToList();
        var picked = await Pick(choiceContext, player, cards);
        // The run would keep them, unlike a fight
        if (combatState == null)
            foreach (var card in cards) player.RunState.RemoveCard(card);
        return picked?.Ability;
    }

    private static async Task<CopyAbilityChoice?> Pick(PlayerChoiceContext choiceContext, Player player, List<CardModel> cards)
    {
        // That screen only has room for 3
        if (cards.Count <= 3)
            return (await CardSelectCmd.FromChooseACardScreen(choiceContext, cards, player)) as CopyAbilityChoice;
        var prompt = new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-CHOOSE_ABILITY.title");
        var picked = await CardSelectCmd.FromSimpleGrid(choiceContext, cards, player, new CardSelectorPrefs(prompt, 1));
        return picked.FirstOrDefault() as CopyAbilityChoice;
    }

    public static async Task RemoveOuch(PlayerChoiceContext choiceContext, Player player, int amount)
    {
        if (player.Creature.GetPower<OuchPower>() is not { } ouch || amount <= 0) return;
        await PowerCmd.ModifyAmount(choiceContext, ouch, -Math.Min(amount, ouch.Amount), player.Creature, null);
    }
}
