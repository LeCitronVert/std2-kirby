using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// "1/3" next to the Ouch! icon, above the energy counter. Faded while there's no Copy Ability to lose. Shown for Kirby,
/// and anyone else who gets a Copy Ability. Visual only.
/// </summary>
public static class OuchCounter
{
    private const string FontPath = "res://fonts/kreon_bold.ttf";
    private static readonly Vector2 Size = new(128f, 60f);
    private static readonly Vector2 IconSize = new(48f, 60f); // ouch.png x1.5
    private static readonly Color Empty = new("fff6e2");
    private static readonly Color Hurt = new("ff6b6b");

    public static void Attach(Control energyCounter, Player player)
    {
        var root = new Control { Name = "KirbyOuchCounter", Size = Size, Position = new Vector2(0f, -Size.Y - 14f), Visible = false };
        root.AddChild(new TextureRect
        {
            Texture = ResourceLoader.Load<Texture2D>("ui/ouch.png".ImagePath()),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            Size = IconSize,
            Position = new Vector2(8f, 0f),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        });
        var label = new Label
        {
            Position = new Vector2(IconSize.X + 12f, 0f),
            Size = new Vector2(Size.X - IconSize.X - 12f, Size.Y),
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        if (ResourceLoader.Exists(FontPath)) label.AddThemeFontOverride("font", ResourceLoader.Load<Font>(FontPath));
        label.AddThemeFontSizeOverride("font_size", 34);
        label.AddThemeColorOverride("font_outline_color", new Color("4d1326"));
        label.AddThemeConstantOverride("outline_size", 14);
        root.AddChild(label);

        root.MouseEntered += () => NHoverTipSet
            .CreateAndShow(root, [HoverTipFactory.FromPower<OuchPower>(), KirbyHoverTips.CopyAbility])
            ?.SetGlobalPosition(root.GlobalPosition + new Vector2(Size.X + 20f, -200f));
        root.MouseExited += () => NHoverTipSet.Remove(root);
        energyCounter.AddChild(root);

        EveryFrame.While(root, () =>
        {
            var hasAbility = CopyAbilityState.Ability(player) != null;
            root.Visible = hasAbility || player.IsKirby();
            if (!root.Visible) return;
            var ouch = player.Creature.GetPowerAmount<OuchPower>();
            label.Text = $"{ouch}/{CopyAbilityState.MaxOuch(player)}";
            label.AddThemeColorOverride("font_color", ouch > 0 ? Hurt : Empty);
            root.Modulate = new Color(1f, 1f, 1f, hasAbility ? 1f : 0.5f);
        });
    }
}
