using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>
/// "(name) Ability": shows the ability Kirby has (<see cref="CopyAbilityState"/>). Unblocked attack damage gives him
/// Ouch!. However this power gets removed, the ability is lost.
/// </summary>
public class CopyAbilityPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    /// <summary>Set before removing it for another ability: nothing is lost then.</summary>
    public bool IsBeingReplaced { get; set; }

    private CopyAbility? Ability => IsMutable && Owner?.Player is { } player ? CopyAbilityState.Ability(player) : null;

    public override LocString Title
    {
        get
        {
            var title = new LocString("powers", Id.Entry + ".title");
            title.Add("Ability", Ability?.Name ?? "Copy");
            return title;
        }
    }

    public override string CustomPackedIconPath => (Ability ?? CopyAbilities.Copy).IconPath;
    public override string CustomBigIconPath => (Ability ?? CopyAbilities.Copy).BigIconPath;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [KirbyHoverTips.CopyAbility, HoverTipFactory.FromPower<OuchPower>()];

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || Owner.IsDead || result.UnblockedDamage <= 0 || !props.IsPoweredAttack()) return;
        await CopyAbilityCmd.GainOuch(choiceContext, Owner);
    }

    /// <summary>Blood Ninja: 1 Blood for each hit that deals unblocked damage.</summary>
    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner || target.Side == Owner.Side || result.UnblockedDamage <= 0) return;
        if (Owner.Player is { } player && AbilityGauges.Has(player, CopyAbilities.BloodNinja))
            await ShionInterop.GainBlood(choiceContext, Owner, 1, null);
    }

    /// <summary>Spire U.F.O.: 1 Star for each card still in his hand.</summary>
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || Owner.Player is not { } player) return;
        if (!AbilityGauges.Has(player, CopyAbilities.SpireUfo)) return;
        var cards = PileType.Hand.GetPile(player).Cards.Count;
        if (cards > 0) await PlayerCmd.GainStars(cards, player);
    }

    /// <summary>In multiplayer Kirby can be knocked out and come back: he keeps them.</summary>
    public override bool ShouldPowerBeRemovedOnDeath(PowerModel power) =>
        power.Owner != Owner || power is not (CopyAbilityPower or OuchPower or WheelieRiderPower);

    public override async Task AfterRemoved(Creature oldOwner)
    {
        if (IsBeingReplaced || oldOwner.Player is not { } player || !CombatManager.Instance.IsInProgress) return;
        CopyAbilityState.AbilityId[player] = "";
        CopyAbilityState.Ouch[player] = 0;
        if (oldOwner.GetPower<PowerComboPower>() is { } combo) combo.OtherAbility = null;
        await PowerCmd.Remove<WheelieRiderPower>(oldOwner);
        await PowerCmd.Remove<OuchPower>(oldOwner);
        await AbilityCards.ChangeBack(player);
        await AbilityGauges.Update(player);
        await CopyAbilityCmd.AfterLost(oldOwner);
    }

    /// <summary>The start of the fight, once the other mods have reset their gauges for it.</summary>
    public override Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player == Owner.Player && player.PlayerCombatState?.TurnNumber == 1) AbilityGauges.OpenKudos(player);
        return Task.CompletedTask;
    }

    /// <summary>Azure Plasma is lost when Kirby Overheats.</summary>
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount,
        Creature? applier, CardModel? cardSource)
    {
        if (power.Owner == Owner && amount > 0 && Owner.Player is { } player && AbilityGauges.IsLostWith(player, power))
            await PowerCmd.Remove(this);
    }
}
