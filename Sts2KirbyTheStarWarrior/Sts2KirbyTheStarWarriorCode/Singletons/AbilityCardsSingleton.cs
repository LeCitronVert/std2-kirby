using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Singletons;

/// <summary>Changes back the card that made Kirby lose his ability. Not in the ability's power, which is gone by then.</summary>
public class AbilityCardsSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override Task AfterCardChangedPilesLate(CardModel card, PileType oldPileType, AbstractModel? clonedBy) =>
        oldPileType == PileType.Play && card.Pile is { Type: not PileType.Exhaust } ? AbilityCards.ChangeBackAfterPlay(card) : Task.CompletedTask;
}
