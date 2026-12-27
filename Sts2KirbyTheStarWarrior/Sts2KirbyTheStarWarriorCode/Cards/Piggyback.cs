using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Multiplayer. Ride another player: see <see cref="RidingPower"/> and <see cref="MountPower"/>. (Every other player gets an Ethereal Piggyback.)</summary>
public class Piggyback() : Sts2KirbyTheStarWarriorCard(1, CardType.Skill, CardRarity.Rare, TargetType.AnyAlly)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<RidingPower>(), HoverTipFactory.FromPower<MountPower>(), HoverTipFactory.FromCard<TeamAttack>(IsUpgraded)];

    /// <summary>Nobody rides a rider: not while carrying someone.</summary>
    protected override bool IsPlayable => CombatState == null || !Owner.Creature.HasPower<MountPower>();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        var mount = play.Target;
        // For the same reason, a target that rides someone sends him to whoever carries it
        if (mount.GetPower<RidingPower>()?.Mount is { } carrier) mount = carrier;
        if (mount == Owner.Creature || CombatState is not { } combatState) return;

        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Remove<RidingPower>(Owner.Creature);
        var ride = await PowerCmd.Apply<RidingPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        if (ride != null) await ride.GetOn(choiceContext, mount, IsUpgraded);

        if (!IsUpgraded) return;
        foreach (var other in combatState.Players.Where(p => p != Owner && p.Creature != mount && p.Creature.IsAlive).ToList())
        {
            var copy = combatState.CreateCard<Piggyback>(other);
            CardCmd.ApplyKeyword(copy, CardKeyword.Ethereal);
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner);
        }
    }
}
