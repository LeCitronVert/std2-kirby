using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>Making and playing Air Bullets.</summary>
public static class AirBulletCmd
{
    /// <param name="isEnchanted">Each one gets its own random enchantment.</param>
    public static async Task AddToHand(Player player, int count, bool isUpgraded, bool isEnchanted = false)
    {
        if (count <= 0 || player.Creature.CombatState is not { } combatState) return;
        var bullets = new List<CardModel>();
        for (var i = 0; i < count; i++)
        {
            var bullet = Create(combatState, player, isUpgraded);
            if (isEnchanted) RandomEnchantment.Apply(bullet, player);
            bullets.Add(bullet);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(bullets, PileType.Hand, player);
    }

    /// <summary>Plays new ones, one after the other. They end up in the Exhaust Pile.</summary>
    public static async Task Play(PlayerChoiceContext choiceContext, Player player, int count, bool isUpgraded)
    {
        for (var i = 0; i < count; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding || player.Creature.CombatState is not { } combatState) return;
            await CardCmd.AutoPlay(choiceContext, Create(combatState, player, isUpgraded), null);
        }
    }

    private static CardModel Create(ICombatState combatState, Player player, bool isUpgraded)
    {
        var bullet = combatState.CreateCard<AirBullet>(player);
        if (isUpgraded) CardCmd.Upgrade(bullet, CardPreviewStyle.None);
        return bullet;
    }
}
