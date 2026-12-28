using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// "BeAm AtTaCk": 40 damage to ALL enemies, double to Minions and outside of Elite and Boss fights. Overused
/// (<see cref="BeamAttackOveruse"/>, counted per player), it kills its user once the beam is fired: the damage is only dealt if
/// they survive that.
/// </summary>
public class BeamAttack() : Sts2KirbyTheStarWarriorCard(0, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    /// <summary>Hyperbeam's.</summary>
    private const float CastSeconds = 0.5f;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(40M),
        new ExtraDamageVar(40M),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, target) => IsDoubled(card, target) ? 1M : 0M),
    ];

    /// <summary>The picture gets worse with its owner's uses.</summary>
    public override string CustomPortraitPath => ArtName(ArtStage).BigCardImagePath();
    public override string PortraitPath => ArtName(ArtStage).CardImagePath();
    public override IEnumerable<string> AllPortraitPaths =>
        Enumerable.Range(0, BeamAttackOveruse.Limit + 1).Select(stage => ArtName(stage).CardImagePath());

    private int ArtStage => IsMutable && Owner is { } player ? Math.Min(BeamAttackOveruse.Uses[player], BeamAttackOveruse.Limit) : 0;

    private static string ArtName(int stage) => stage == 0 ? "beam_attack.png" : $"beam_attack_{stage}.png";

    /// <summary>Without a target (the text of the card), only when it's true of every enemy.</summary>
    private static bool IsDoubled(CardModel card, Creature? target)
    {
        if (card.CombatState is not { } combat) return false;
        if (combat.Encounter?.RoomType is not (RoomType.Elite or RoomType.Boss)) return true;
        return target?.IsSecondaryEnemy ?? false;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        KirbySounds.Play(KirbySounds.BeamAttack);
        var attack = DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).TargetingAllOpponents(combatState)
            .WithHitFx("vfx/vfx_attack_blunt").SpawningHitVfxOnEachCreature();
        if (play.IsFirstInSeries && BeamAttackOveruse.Use(Owner))
        {
            await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", CastSeconds);
            await FailboatSequence.Play(Owner.Creature, await FireBeam());
            await CreatureCmd.Kill(Owner.Creature, this);
            if (Owner.Creature.IsDead) return;
            attack.WithNoAttackerAnim(); // Already fired
        }
        else
        {
            attack.WithAttackerAnim("Cast", CastSeconds).BeforeDamage(FireBeam);
        }
        await attack.Execute(choiceContext);

        Task<Node?> FireBeam() => BeamAttackVfx.Fire(Owner.Creature, combatState.Enemies.Where(e => e.IsAlive).ToList());
    }

    /// <summary>What it changes is in <see cref="BeamAttackOveruse"/>.</summary>
    protected override void OnUpgrade()
    {
    }
}
