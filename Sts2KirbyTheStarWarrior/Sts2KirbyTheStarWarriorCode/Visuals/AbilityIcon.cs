using Godot;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// The Copy Ability a creature would give, above it ("?" for a random one, crossed out for none). Only Kirby's own player sees
/// them. Clicking it shows what it would do to the deck. Visual only, polled: Copen and Gunvolt's changes when they swap.
/// </summary>
public static class AbilityIcon
{
    private const float Size = 48f;

    /// <summary>Above the intents.</summary>
    private const float GapOverIntents = 22f;

    /// <summary>Lowest top position on screen, so that tall enemies' icon stays under the top bar.</summary>
    private const float ScreenTop = 90f;

    private static readonly string NonePath = "abilities/none.png".ImagePath();

    public static void Attach(NCreature node)
    {
        var icon = new TextureRect
        {
            Name = "KirbyAbilityIcon",
            Size = new Vector2(Size, Size),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            Visible = false,
        };
        icon.MouseEntered += () => NHoverTipSet
            .CreateAndShow(icon, [KirbyHoverTips.Gives(CopyAbilities.From(node.Entity)), KirbyHoverTips.CopyAbility])
            ?.SetGlobalPosition(icon.GlobalPosition + new Vector2(Size + 12f, 0f));
        icon.MouseExited += () => NHoverTipSet.Remove(icon);
        icon.GuiInput += input =>
        {
            if (input is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true }) return;
            if (LocalContext.GetMe(node.Entity.CombatState) is not { } me) return;
            if (CopyAbilities.From(node.Entity) is not { } ability || ability == CopyAbilities.Random) return;
            icon.AcceptEvent();
            AbilityForecastScreen.Open(me, ability);
        };
        node.AddChild(icon);

        string? shownPath = null;
        EveryFrame.While(icon, () =>
        {
            icon.Visible = ShouldShow(node.Entity);
            // It must not get in the way of aiming a card at what's under it
            var hoverable = icon.Visible && !NTargetManager.Instance.IsInSelection;
            icon.MouseFilter = hoverable ? Control.MouseFilterEnum.Pass : Control.MouseFilterEnum.Ignore;
            if (!hoverable) NHoverTipSet.Remove(icon);
            if (!icon.Visible) return;

            var path = CopyAbilities.From(node.Entity)?.IconPath ?? NonePath;
            if (path != shownPath)
            {
                shownPath = path;
                NHoverTipSet.Remove(icon); // It would still name the previous ability
                icon.Texture = ResourceLoader.Load<Texture2D>(path);
            }
            var center = node.Hitbox.Position.X + node.Hitbox.Size.X * 0.5f;
            icon.Position = new Vector2(center - Size * 0.5f, node.IntentContainer.Position.Y - Size - GapOverIntents);
            if (icon.GlobalPosition.Y < ScreenTop) icon.GlobalPosition = new Vector2(icon.GlobalPosition.X, ScreenTop);
        });
    }

    private static bool ShouldShow(Creature creature) =>
        creature.IsAlive
        && LocalContext.GetMe(creature.CombatState) is { } me && me.IsKirby() && creature != me.Creature
        && !creature.HasPower<InhaledPower>();
}
