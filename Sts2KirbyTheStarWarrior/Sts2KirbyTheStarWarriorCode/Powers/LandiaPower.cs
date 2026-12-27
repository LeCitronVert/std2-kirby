using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>For that many turns: whenever its owner uses a Spitting attack, Landia hits the same enemies for the same damage (what each hit dealt, Block included).</summary>
public class LandiaPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker != Owner || !AirDropPower.IsSpitting(command.ModelSource)) return;
        var hits = command.Results.SelectMany(hit => hit).ToList();
        Flash();
        foreach (var hit in hits)
        {
            if (!hit.Receiver.IsHittable || hit.TotalDamage <= 0) continue;
            VfxCmd.PlayOnCreatureCenter(hit.Receiver, "vfx/vfx_attack_slash");
            // Unpowered: this damage already counts Strength, Vulnerable...
            await CreatureCmd.Damage(choiceContext, hit.Receiver, hit.TotalDamage, ValueProp.Unpowered, Owner);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == Owner.Side && participants.Contains(Owner)) await PowerCmd.Decrement(this);
    }
}
