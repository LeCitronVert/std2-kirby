using HarmonyLib;
using MegaCrit.Sts2.Core.Commands.Builders;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>The next Attack card deals that many percent more damage and hits all enemies.</summary>
public class UltraChargePower : NextAttackDamagePower
{
    /// <summary>
    /// The game has no way to change an attack's targets once they're chosen, so this writes the command's private fields, as
    /// TargetingAllOpponents would have. Each hit of a random attack hits everyone.
    /// </summary>
    public override Task BeforeAttack(AttackCommand command)
    {
        if (command.Attacker != Owner || !IsMyAttack(command.ModelSource)) return Task.CompletedTask;
        var fields = Traverse.Create(command);
        fields.Property(nameof(AttackCommand.SingleTarget)).SetValue(null);
        fields.Property(nameof(AttackCommand.IsRandomlyTargeted)).SetValue(false);
        fields.Field("_combatState").SetValue(CombatState);
        return Task.CompletedTask;
    }
}
