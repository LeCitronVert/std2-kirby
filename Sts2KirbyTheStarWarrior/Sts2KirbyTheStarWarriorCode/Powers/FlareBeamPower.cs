using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>The next Attack card is played an additional time. The amount is how many of them.</summary>
public class FlareBeamPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount) =>
        card.Type == CardType.Attack && card.Owner == Owner.Player ? playCount + 1 : playCount;

    /// <summary>Only called when this power changed the count.</summary>
    public override async Task AfterModifyingCardPlayCount(CardModel card) => await PowerCmd.Decrement(this);
}
