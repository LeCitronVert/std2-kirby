using MegaCrit.Sts2.Core.Entities.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// A card made for a Copy Ability, that Kirby's Ability cards become. Its rarity comes from its slot
/// (<see cref="AbilityRarities"/>). Only abilities give it: Kirby's card pool leaves it out of rewards, shops and random cards.
/// </summary>
public abstract class AbilityReplacementCard(int cost, CardType type, TargetType target) :
    Sts2KirbyTheStarWarriorCard(cost, type, CardRarity.Token, target)
{
    public override CardRarity Rarity => AbilityRarities.Of(Id.Entry);
}
