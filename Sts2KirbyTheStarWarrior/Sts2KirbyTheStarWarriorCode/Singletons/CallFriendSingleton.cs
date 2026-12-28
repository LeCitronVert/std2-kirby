using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Singletons;

/// <summary>Takes the Call Friend! cards that sit out this fight out of it.</summary>
public class CallFriendSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeCombatStart()
    {
        foreach (var player in CombatManager.Instance.DebugOnlyGetState()?.Players ?? [])
        {
            var resting = new List<CardModel>();
            foreach (var card in player.PlayerCombatState?.AllCards.OfType<CallFriend>().ToList() ?? [])
            {
                if (card.DeckVersion is not CallFriend deckCard || CallFriend.FightsLeft[deckCard] <= 0) continue;
                CallFriend.FightsLeft[deckCard]--;
                resting.Add(card);
            }
            await CardPileCmd.RemoveFromCombat(resting, skipVisuals: true);
        }
    }
}
