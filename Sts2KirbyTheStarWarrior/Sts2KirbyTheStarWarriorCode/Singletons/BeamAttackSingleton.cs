using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Singletons;

/// <summary>
/// Brings the BeAm AtTaCk uses of every player down around fights, whether or not they still have the card, and remembers whose
/// last death it caused.
/// </summary>
public class BeamAttackSingleton() : CustomSingletonModel(HookType.Combat)
{
    public override Task BeforeCombatStart()
    {
        if (CombatManager.Instance.DebugOnlyGetState() is { Encounter: { } encounter } combat)
            foreach (var player in combat.Players) BeamAttackOveruse.OnFightStart(player, encounter.RoomType);
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        foreach (var player in room.CombatState.Players) BeamAttackOveruse.OnFightEnd(player, room.RoomType);
        return Task.CompletedTask;
    }

    public override Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature.Player is { } player && !wasRemovalPrevented)
            BeamAttackOveruse.WasGotten[player] = source is BeamAttack card && card.Owner == player;
        return Task.CompletedTask;
    }
}
