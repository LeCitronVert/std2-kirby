using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>On another player's back (Piggyback): attacks deal 2 less damage, and an Ethereal Team Attack every turn.</summary>
public class RidingPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    private const decimal Reduction = 2M;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Reduction", Reduction)];

    public Creature? Mount { get; private set; }
    private bool _upgraded;

    public async Task GetOn(PlayerChoiceContext choiceContext, Creature mount, bool upgraded)
    {
        AssertMutable();
        Mount = mount;
        _upgraded = upgraded;
        if (!mount.HasPower<MountPower>()) await PowerCmd.Apply<MountPower>(choiceContext, mount, 1, Owner, null);
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay) =>
        target == Owner && props.IsPoweredAttack() ? -Reduction : 0M;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player) return;
        var card = CombatState.CreateCard<TeamAttack>(player);
        CardCmd.ApplyKeyword(card, CardKeyword.Ethereal);
        if (_upgraded) CardCmd.Upgrade(card, CardPreviewStyle.None);
        await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, player);
    }

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature == Mount) await PowerCmd.Remove(this);
    }

    public override async Task AfterRemoved(Creature oldOwner)
    {
        var players = oldOwner.CombatState?.Players ?? [];
        if (Mount == null || players.Any(p => p.Creature.GetPower<RidingPower>()?.Mount == Mount)) return;
        await PowerCmd.Remove<MountPower>(Mount);
    }
}
