using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>The next Spitting attacks deal 3 more damage per hit. A card is one attack, however many hits it has.</summary>
public class AirDropPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public const decimal Bonus = 3M;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Bonus", Bonus)];

    public static bool IsSpitting(AbstractModel? source) =>
        source is CardModel card && card.Tags.Contains(KirbyCardTags.Spitting);

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay) =>
        dealer == Owner && IsSpitting(cardSource) && props.IsPoweredAttack() ? Bonus : 0M;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // Team Attack's attack comes later
        if (cardPlay.Card.Owner == Owner.Player && cardPlay.Card is not TeamAttack && IsSpitting(cardPlay.Card))
            await PowerCmd.Decrement(this);
    }

    /// <summary>The attacks that don't come from playing a card (<see cref="TeamAttackPower"/>).</summary>
    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker == Owner && command.CardPlay == null && IsSpitting(command.ModelSource))
            await PowerCmd.Decrement(this);
    }
}
