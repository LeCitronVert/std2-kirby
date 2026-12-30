using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>Whenever its owner attacks with an Attack card, removes that many random buffs from each enemy hit.</summary>
public class BeamWhipPower : Sts2KirbyTheStarWarriorPower
{
    /// <summary>
    /// Buffs that the enemies' own logic needs. Removing them would crash (Skittish), kill the player (Sandpit), keep the fight from
    /// ending as it should (Minion), skip a phase, leave an enemy asleep or underground, or lose what it stole.
    /// </summary>
    private static readonly HashSet<Type> Kept =
    [
        typeof(AdaptablePower), typeof(AsleepPower), typeof(BackAttackLeftPower), typeof(BackAttackRightPower),
        typeof(BattlewornDummyTimeLimitPower), typeof(BurrowedPower), typeof(EscapeArtistPower), typeof(FlutterPower),
        typeof(HatchPower), typeof(HeistPower), typeof(IllusionPower), typeof(InfestedPower), typeof(MinionPower),
        typeof(PossessSpeedPower), typeof(PossessStrengthPower), typeof(ReattachPower), typeof(SandpitPower),
        typeof(SkittishPower), typeof(SlumberPower), typeof(SoarPower), typeof(SteamEruptionPower), typeof(StockPower),
        typeof(SurprisePower), typeof(SwipePower), typeof(ThieveryPower),
    ];

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker != Owner || Owner.Player is not { } player) return;
        if (command.ModelSource is not CardModel { Type: CardType.Attack }) return;
        var enemies = command.Results.SelectMany(hit => hit).Select(result => result.Receiver).Distinct()
            .Where(c => c.Side != Owner.Side && c.IsHittable).ToList();
        foreach (var enemy in enemies)
        {
            for (var i = 0; i < Amount; i++)
            {
                if (player.RunState.Rng.CombatTargets.NextItem(RemovableBuffs(enemy)) is not { } buff) break;
                Flash();
                await PowerCmd.Remove(buff);
            }
        }
    }

    // Not IsVisible: it depends on whose screen it is, and all players must pick the same buff
    private static List<PowerModel> RemovableBuffs(Creature enemy) =>
        enemy.Powers.Where(p => p.TypeForCurrentAmount == PowerType.Buff && !Kept.Contains(p.GetType())).ToList();
}
