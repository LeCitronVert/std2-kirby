using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Each hit that deals unblocked Spitting damage inflicts that much of 3 different random debuffs.</summary>
public class StarRodPower : Sts2KirbyTheStarWarriorPower
{
    private const int DebuffsPerHit = 3;
    private const int Debuffs = 6;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Spitting];

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner || target.Side == Owner.Side || result.UnblockedDamage <= 0 || target.IsDead) return;
        if (!AirDropPower.IsSpitting(cardSource) || !props.IsPoweredAttack() || Owner.Player is not { } player) return;
        Flash();
        var left = Enumerable.Range(0, Debuffs).ToList();
        for (var i = 0; i < DebuffsPerHit; i++)
        {
            var debuff = player.RunState.Rng.CombatCardSelection.NextItem(left);
            left.Remove(debuff);
            await Inflict(choiceContext, target, debuff);
        }
    }

    private Task Inflict(PlayerChoiceContext choiceContext, Creature target, int debuff) => debuff switch
    {
        0 => PowerCmd.Apply<WeakPower>(choiceContext, target, Amount, Owner, null),
        1 => PowerCmd.Apply<VulnerablePower>(choiceContext, target, Amount, Owner, null),
        2 => PowerCmd.Apply<DebilitatePower>(choiceContext, target, Amount, Owner, null),
        3 => PowerCmd.Apply<PoisonPower>(choiceContext, target, Amount, Owner, null),
        4 => PowerCmd.Apply<DoomPower>(choiceContext, target, Amount, Owner, null),
        _ => PowerCmd.Apply<DemisePower>(choiceContext, target, Amount, Owner, null),
    };
}
