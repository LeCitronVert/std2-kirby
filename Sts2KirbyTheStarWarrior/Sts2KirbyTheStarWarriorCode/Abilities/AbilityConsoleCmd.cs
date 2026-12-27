using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Runs;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>"ability BEAM" in the console: gives Kirby that Copy Ability. The game finds the command by itself.</summary>
public class AbilityConsoleCmd : AbstractConsoleCmd
{
    public override string CmdName => "ability";
    public override string Args => "<ability-id:string>";
    public override string Description => "Gives Kirby a Copy Ability ('YO_YO', not 'Yo-Yo'). Outside of a fight, he has it from the next one.";
    public override bool IsNetworked => true;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        if (issuingPlayer == null || !RunManager.Instance.IsInProgress)
            return new CmdResult(false, "A run does not appear to be in progress.");
        if (!issuingPlayer.IsKirby()) return new CmdResult(false, "Only Kirby can have a Copy Ability.");
        if (args.Length == 0) return new CmdResult(false, "No ability specified.");
        if (issuingPlayer.Creature.IsDead) return new CmdResult(false, "Kirby is dead.");

        var id = args[0].ToUpperInvariant();
        if (CopyAbilities.Get(id) is not { } ability) return new CmdResult(false, $"Ability '{id}' not found.");

        var message = $"Kirby got the {ability.Name} ability.";
        if (CombatManager.Instance.IsInProgress)
            return new CmdResult(CopyAbilityCmd.Gain(new BlockingPlayerChoiceContext(), issuingPlayer, ability), true, message);
        CopyAbilityState.AbilityId[issuingPlayer] = ability.Id;
        return new CmdResult(true, message);
    }

    public override CompletionResult GetArgumentCompletions(Player? player, string[] args) =>
        args.Length <= 1
            ? CompleteArgument(CopyAbilities.All.Select(a => a.Id), [], args.FirstOrDefault() ?? "")
            : base.GetArgumentCompletions(player, args);
}
