using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Boomerang X: applies X Weak, or X Vulnerable. All of a player's Boomerang cards switch each time they play any card,
/// starting with Weak in each fight.
/// </summary>
public static class BoomerangCmd
{
    /// <summary>Counted in the fight's history, which is the same for every player. The card being played isn't in it yet.</summary>
    private static bool GivesVulnerable(CardModel card) => card.CombatState != null
        && CombatManager.Instance.History.CardPlaysFinished.Count(e => e.CardPlay.Player == card.Owner) % 2 == 1;

    public static async Task Apply(PlayerChoiceContext choiceContext, CardModel card, IEnumerable<Creature> targets)
    {
        var kirby = card.Owner.Creature;
        var amount = card.DynamicVars[BoomerangVar.Key].BaseValue + kirby.GetPowerAmount<CleavingCutterPower>();
        var alive = targets.Where(t => t.IsAlive).ToList();
        if (GivesVulnerable(card)) await PowerCmd.Apply<VulnerablePower>(choiceContext, alive, amount, kirby, card);
        else await PowerCmd.Apply<WeakPower>(choiceContext, alive, amount, kirby, card);
    }

    /// <summary>For the card's text: which one it would apply now.</summary>
    public static void AddToDescription(CardModel card, LocString description) =>
        description.Add("GivesVulnerable", GivesVulnerable(card));
}
