using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

public static class InhaleCmd
{
    /// <summary>
    /// Puts the enemies in Kirby's mouth, and a card to swallow them and one to spit them in his hand (upgraded if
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
        InhaledEnemyCard[] cards = [combatState.CreateCard<TSwallow>(kirby), combatState.CreateCard<TSpit>(kirby)];
        foreach (var created in cards)
        {
            created.InhaledEnemies = inhaled;
            if (card.IsUpgraded) CardCmd.Upgrade(created, CardPreviewStyle.None);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, kirby);
    }
}
