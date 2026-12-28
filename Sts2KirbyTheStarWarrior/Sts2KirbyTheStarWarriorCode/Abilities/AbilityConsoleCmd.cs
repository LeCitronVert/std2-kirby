using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Runs;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>"ability BEAM" in the console: gives Kirby that Copy Ability. The game finds the command by itself.</summary>
public class AbilityConsoleCmd : AbstractConsoleCmd
{
    /// <summary>Instead of an ability's ID: loses the current one.</summary>
    private const string None = "NONE";

    public override string CmdName => "ability";
    public override string Args => "<ability-id:string>";
    public override string Description => "Gives Kirby a Copy Ability ('YO_YO', not 'Yo-Yo'). Outside of a fight, he has it from the next one. 'NONE' discards the one he has.";
    public override bool IsNetworked => true;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        if (issuingPlayer == null || !RunManager.Instance.IsInProgress)
            return new CmdResult(false, "A run does not appear to be in progress.");
        if (!issuingPlayer.IsKirby()) return new CmdResult(false, "Only Kirby can have a Copy Ability.");
        if (args.Length == 0) return new CmdResult(false, "No ability specified.");
        if (issuingPlayer.Creature.IsDead) return new CmdResult(false, "Kirby is dead.");

        var id = args[0].ToUpperInvariant();
        if (id == None) return Discard(issuingPlayer);
        if (CopyAbilities.Get(id) is not { } ability) return new CmdResult(false, $"Ability '{id}' not found.");

        var message = $"Kirby got the {ability.Name} ability.";
        if (CombatManager.Instance.IsInProgress)
            return new CmdResult(CopyAbilityCmd.Gain(new BlockingPlayerChoiceContext(), issuingPlayer, ability), true, message);
        CopyAbilityState.AbilityId[issuingPlayer] = ability.Id;
        return new CmdResult(true, message);
    }

    /// <summary>Wheelie Rider goes too, with the ability that would come back after it.</summary>
    private static CmdResult Discard(Player player)
    {
        if (CopyAbilityState.Ability(player) is not { } ability) return new CmdResult(false, "Kirby has no Copy Ability.");

        var message = $"Kirby lost the {ability.Name} ability.";
        if (CombatManager.Instance.IsInProgress)
            return new CmdResult(PowerCmd.Remove<CopyAbilityPower>(player.Creature), true, message);
        CopyAbilityState.AbilityId[player] = "";
        CopyAbilityState.Ouch[player] = 0;
        return new CmdResult(true, message);
    }

    public override CompletionResult GetArgumentCompletions(Player? player, string[] args) =>
        args.Length <= 1
            ? CompleteArgument(CopyAbilities.All.Select(a => a.Id).Prepend(None), [], args.FirstOrDefault() ?? "")
            : base.GetArgumentCompletions(player, args);
}
