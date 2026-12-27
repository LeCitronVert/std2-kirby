using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>An inhaled enemy is see-through. Visual only.</summary>
public static class InhaledVisuals
{
    public static void Fade(Creature enemy, bool inhaled)
    {
        if (NCombatRoom.Instance?.GetCreatureNode(enemy) is not { } node) return;
        node.CreateTween().TweenProperty(node.Visuals, "modulate:a", inhaled ? 0.3f : 1f, 0.25f);
    }
}
