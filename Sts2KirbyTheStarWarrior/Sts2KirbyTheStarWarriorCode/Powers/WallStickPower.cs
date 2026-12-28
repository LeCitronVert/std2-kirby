using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>When an enemy takes damage from the Thorns, they're all used up to give it as much Poison.</summary>
public class WallStickPower : Sts2KirbyTheStarWarriorPower
{
    /// <summary>How the game's ThornsPower deals its damage. With a dealer and no card, nothing else does it that way.</summary>
    private const ValueProp ThornsDamage = ValueProp.Unpowered | ValueProp.SkipHurtAnim;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<ThornsPower>(), HoverTipFactory.FromPower<PoisonPower>()];

    /// <summary>Not called for an enemy that the Thorns kill: they're kept then.</summary>
    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (dealer != Owner || target.Side == Owner.Side || props != ThornsDamage || cardSource != null) return;
        if (result.UnblockedDamage <= 0 || Owner.GetPower<ThornsPower>() is not { Amount: > 0 } thorns) return;
        Flash();
        var amount = thorns.Amount;
        await PowerCmd.Remove(thorns);
        await PowerCmd.Apply<PoisonPower>(choiceContext, target, amount, Owner, null);
    }
}
