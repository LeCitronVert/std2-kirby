using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

public static class InhaleCmd
{
    /// <summary>The number of the last turn he inhaled an enemy in (they start at 1).</summary>
    private static readonly SpireField<PlayerCombatState, int> LastTurn = new(() => 0);

    public static bool HasInhaledThisTurn(Player player) =>
        player.PlayerCombatState is { } combat && LastTurn[combat] == combat.TurnNumber;

    /// <summary>
    /// Puts the enemies (or an ally) in Kirby's mouth, and a card to swallow them and one to spit them in his hand (upgraded if
    /// <paramref name="card"/> is).
    /// </summary>
    public static async Task Inhale<TSwallow, TSpit>(PlayerChoiceContext choiceContext, CardModel card,
        IEnumerable<Creature> enemies) where TSwallow : InhaledEnemyCard where TSpit : InhaledEnemyCard
    {
        var targets = enemies.ToList();
        var kirby = card.Owner;
        if (targets.Count == 0 || kirby.Creature.CombatState is not { } combatState) return;

        SfxCmd.Play(kirby.Character.CastSfx);
        await CreatureCmd.TriggerAnim(kirby.Creature, "Inhale", 0.15f);
        foreach (var enemy in targets) await PowerCmd.Apply<InhaledPower>(choiceContext, enemy, 1, kirby.Creature, card);
        await Cmd.CustomScaledWait(0.25f, InhaledVisuals.PullTime);

        var inhaled = targets.Where(e => e.HasPower<InhaledPower>()).ToList();
        if (inhaled.Count == 0) return;
        if (inhaled.Any(e => e.IsEnemy) && kirby.PlayerCombatState is { } combat) LastTurn[combat] = combat.TurnNumber;
        InhaledEnemyCard[] cards = [combatState.CreateCard<TSwallow>(kirby), combatState.CreateCard<TSpit>(kirby)];
        foreach (var created in cards)
        {
            created.InhaledEnemies = inhaled;
            if (card.IsUpgraded) CardCmd.Upgrade(created, CardPreviewStyle.None);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, kirby);
    }
}
