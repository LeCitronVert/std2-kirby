using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>
/// A bundle of bombs: the amount is how many. When its turns run out, they explode on whoever holds them. Each bundle has its own
/// countdown. Not a buff nor a debuff, so that Artifact and the like leave it alone. Shown by <see cref="BombList"/>.
/// </summary>
public class BombPower : Sts2KirbyTheStarWarriorPower
{
    public const int StartingTurns = 2;
    public const int DamagePerBomb = 2;

    public override PowerType Type => PowerType.None;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    /// <summary>The bomb list replaces its icon.</summary>
    protected override bool IsVisibleInternal => false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Turns", StartingTurns)];

    /// <summary>At 1, they explode at the end of the holder's turn.</summary>
    public int TurnsLeft => DynamicVars["Turns"].IntValue;

    public int ExplosionDamage => Amount * DamagePerBomb * (Applier?.HasPower<BeautifulFireworksPower>() == true ? 2 : 1);

    public override Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        DynamicVars["Turns"].BaseValue = StartingTurns + target.GetPowerAmount<LongerFusePower>();
        return Task.CompletedTask;
    }

    // Before the end of the turn: Block still counts
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        // An earlier bundle may have just killed it
        if (!participants.Contains(Owner) || !Owner.IsAlive) return;
        if (TurnsLeft > 1) DynamicVars["Turns"].BaseValue -= 1M;
        else await Explode(choiceContext);
    }

    private async Task Explode(PlayerChoiceContext choiceContext)
    {
        var (holder, bombs, damage) = (Owner, Amount, ExplosionDamage);
        // Kirby's own bombs aren't damage he deals to himself: his relic would count it
        var dealer = Applier != holder && Applier is { IsAlive: true } ? Applier : null;
        await PowerCmd.Remove(this);
        BombEffects.Explode(holder);
        await Cmd.CustomScaledWait(0.1f, 0.25f);
        await CreatureCmd.Damage(choiceContext, holder, damage, ValueProp.Unpowered, dealer, null, null);
        if (!holder.IsAlive) return;

        var wasBurnt = holder.HasPower<BurntPower>();
        var burnt = await PowerCmd.Apply<BurntPower>(choiceContext, holder, bombs, dealer, null);
        // Burnt goes down at the end of this same turn: without this, 1 bomb would give none
        if (!wasBurnt && burnt != null) burnt.SkipNextDurationTick = true;
    }
}
