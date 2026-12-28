using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Friends;

public static class FriendCmd
{
    /// <summary>In front of Kirby, then further for each other one.</summary>
    private const float Distance = 170f;

    /// <summary>Another Kirby with that ability, and as much HP as this one (current and maximum).</summary>
    public static async Task Summon(PlayerChoiceContext choiceContext, Player player, CopyAbility ability, CardModel card)
    {
        var kirby = player.Creature;
        if (kirby.CombatState is not { } combatState) return;

        var model = (FriendKirby)ModelDb.Monster<FriendKirby>().ToMutable();
        model.Ability = ability;
        model.Palette = FriendColors.PickUnused(combatState, ability);
        var friend = combatState.CreateCreature(model, kirby.Side, null);
        await PlayerCmd.AddPet(friend, player);
        LineUp(kirby);
        await CreatureCmd.SetMaxHp(friend, kirby.MaxHp);
        await CreatureCmd.SetCurrentHp(friend, kirby.CurrentHp);
        await PowerCmd.Apply<FriendPower>(choiceContext, friend, 1, kirby, card);
    }

    /// <summary>All of them again: the game puts every pet back on its owner when one arrives.</summary>
    private static void LineUp(Creature kirby)
    {
        if (NCombatRoom.Instance is not { } room || room.GetCreatureNode(kirby) is not { } kirbyNode) return;
        var place = 1;
        foreach (var friend in kirby.Pets.Where(p => p.IsAlive && p.Monster is FriendKirby))
            if (room.GetCreatureNode(friend) is { } node)
                node.Position = kirbyNode.Position + Vector2.Right * Distance * place++;
    }
}
