using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Strength lost for some of the enemy's turns, because of a card. Each one ends separately.</summary>
public abstract class StrengthLossPower<TSelf, TCard> : CustomTemporaryPowerModelWrapper<TCard, StrengthPower>
    where TSelf : StrengthLossPower<TSelf, TCard> where TCard : CardModel
{
    private int _turns = 1;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override bool InvertInternalPowerAmount => true;
    protected override int LastForXExtraTurns => _turns - 1;

    public static async Task Apply(PlayerChoiceContext choiceContext, Creature target, decimal amount, int turns, CardModel card)
    {
        if (amount <= 0) return;
        var power = (TSelf)ModelDb.Power<TSelf>().ToMutable();
        power._turns = turns;
        await PowerCmd.Apply(choiceContext, power, target, amount, card.Owner.Creature, card);
    }
}
