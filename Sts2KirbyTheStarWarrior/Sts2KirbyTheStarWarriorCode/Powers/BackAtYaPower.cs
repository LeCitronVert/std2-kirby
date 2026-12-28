using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Counts the hits its owner takes from attacks, and gives as many Air Bullets(+) at the start of the next turn. One power per card played.</summary>
public class BackAtYaPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Hits", 0M), new DynamicVar("Upgraded", 0M)];

    public void Upgrade()
    {
        AssertMutable();
        DynamicVars["Upgraded"].BaseValue = 1M;
    }

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || dealer == null || dealer.Side == Owner.Side || !props.IsPoweredAttack()) return Task.CompletedTask;
        Flash();
        DynamicVars["Hits"].BaseValue++;
        return Task.CompletedTask;
    }

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player != Owner.Player) return;
        var (hits, isUpgraded) = (DynamicVars["Hits"].IntValue, DynamicVars["Upgraded"].BaseValue > 0M);
        await PowerCmd.Remove(this);
        await AirBulletCmd.AddToHand(player, hits, isUpgraded);
    }
}
