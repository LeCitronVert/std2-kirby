using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>The Copy Ability a player has, small, on the top right of their character icon. Visual only.</summary>
public static class PortraitAbilityBadge
{
    /// <summary>Part of the character icon's width and height it takes.</summary>
    private const float Scale = 0.5f;

    /// <summary>How far it sticks out of the corner, in the same unit.</summary>
    private const float Overhang = 0.08f;

    public static void Attach(Control characterIcon, Player player)
    {
        var badge = new TextureRect
        {
            Name = "KirbyAbilityBadge",
            AnchorLeft = 1f - Scale + Overhang,
            AnchorRight = 1f + Overhang,
            AnchorTop = -Overhang,
            AnchorBottom = Scale - Overhang,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            Visible = false,
        };
        characterIcon.AddChild(badge);

        string? shownPath = null;
        EveryFrame.While(badge, () =>
        {
            var path = CopyAbilityState.Ability(player)?.IconPath;
            badge.Visible = path != null;
            if (path == null || path == shownPath) return;
            shownPath = path;
            badge.Texture = ResourceLoader.Load<Texture2D>(path);
        });
    }
}
