using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.GameOverScreen;
using MegaCrit.Sts2.Core.Nodes.Screens.RunHistoryScreen;
using MegaCrit.Sts2.Core.Runs;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// The game over screen's own text for a player killed by overusing BeAm AtTaCk, instead of the encounter's. The run history
/// keeps the encounter's: the saved run doesn't say what the killing blow was.
/// </summary>
[HarmonyPatch(typeof(NGameOverScreen), "InitializeBannerAndQuote")]
public static class BeamAttackGameOverPatch
{
    [HarmonyPostfix]
    public static void Postfix(Player ____localPlayer, RunHistory ____history, ref string ____encounterQuote)
    {
        if (!BeamAttackOveruse.WasGotten[____localPlayer]) return;
        if (NRunHistory.GetGameOverType(____history) != GameOverType.CombatDeath) return;
        var text = new LocString("cards", ModelDb.Card<BeamAttack>().Id.Entry + ".loss");
        ____localPlayer.Character.AddDetailsTo(text);
        ____encounterQuote = new LocString("game_over_screen", "ENCOUNTER_QUOTE_LEFT").GetRawText() + text.GetFormattedText()
            + new LocString("game_over_screen", "ENCOUNTER_QUOTE_RIGHT").GetRawText();
    }
}
