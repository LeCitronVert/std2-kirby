using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>Counting, giving and using bombs (<see cref="BombPower"/>).</summary>
public static class BombCmd
{
    public static int Count(Creature creature) => creature.GetPowerInstances<BombPower>().Sum(bundle => bundle.Amount);

    /// <summary>A new bundle, with its own countdown.</summary>
    public static async Task Give(PlayerChoiceContext choiceContext, Creature target, int bombs, CardModel card) =>
        await PowerCmd.Apply<BombPower>(choiceContext, target, bombs, card.Owner.Creature, card);

    /// <summary>"Bomb X": uses that many, the oldest bundle first. False, and uses none, when there aren't enough.</summary>
    public static async Task<bool> TryUse(PlayerChoiceContext choiceContext, Creature creature, int bombs)
    {
        if (Count(creature) < bombs) return false;
        foreach (var bundle in creature.GetPowerInstances<BombPower>().ToList())
        {
            var used = Math.Min(bombs, bundle.Amount);
            await PowerCmd.ModifyAmount(choiceContext, bundle, -used, null, null);
            bombs -= used;
            if (bombs == 0) break;
        }
        return true;
    }
}
