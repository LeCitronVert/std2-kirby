using Godot;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// The bombs a creature holds, one icon per bundle, the first to be used on the left. On the bomb: the turns before it explodes, in
/// red when it's at the end of this one. Above it: how many bombs. Over players' heads, at enemies' feet (their intents are over
/// their heads). Visual only, polled.
/// </summary>
public static class BombList
{
    private const string FontPath = "res://fonts/kreon_bold.ttf";
    private const int PerRow = 4;
    private const float BombScale = 2.5f;
    private const float Gap = 10f;
    private const ulong FuseFrameTime = 120; // ms
    private const ulong LastTurnFuseFrameTime = 60;

    private static readonly Vector2 SlotSize = new(82f, 90f); // The fuse's sparks included
    private static readonly Vector2 BombCenter = new(48f, 65f);
    private static readonly Color Normal = new("fff6e2");
    private static readonly Color LastTurn = new("ff6b6b");
    private static readonly Color Outline = new("1d1010");

    public static void Attach(NCreature node)
    {
        var root = new Control { Name = "KirbyBombList", MouseFilter = Control.MouseFilterEnum.Ignore };
        node.AddChild(root);
        var slots = new List<Slot>();

        EveryFrame.While(root, () =>
        {
            var creature = node.Entity;
            List<BombPower> bundles = creature.IsAlive ? creature.GetPowerInstances<BombPower>().ToList() : [];
            while (slots.Count > bundles.Count)
            {
                slots[^1].Remove();
                slots.RemoveAt(slots.Count - 1);
            }
            while (slots.Count < bundles.Count) slots.Add(new Slot(root));
            if (bundles.Count == 0) return;

            var hitbox = node.Hitbox;
            var bottom = creature.IsPlayer ? hitbox.Position.Y - Gap : hitbox.Position.Y + hitbox.Size.Y;
            root.Position = new Vector2(hitbox.Position.X + hitbox.Size.X * 0.5f, bottom);
            for (var i = 0; i < slots.Count; i++)
            {
                var row = i / PerRow;
                var inRow = Math.Min(PerRow, slots.Count - row * PerRow);
                slots[i].Update(bundles[i], new Vector2((i % PerRow - inRow * 0.5f) * SlotSize.X, -(row + 1) * SlotSize.Y));
            }
        });
    }

    private static Label CreateLabel(Vector2 position, Vector2 size, int fontSize, int outlineSize)
    {
        var label = new Label
        {
            Position = position,
            Size = size,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        if (ResourceLoader.Exists(FontPath)) label.AddThemeFontOverride("font", ResourceLoader.Load<Font>(FontPath));
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", Normal);
        label.AddThemeColorOverride("font_outline_color", Outline);
        label.AddThemeConstantOverride("outline_size", outlineSize);
        return label;
    }

    /// <summary>One bundle's icon.</summary>
    private sealed class Slot
    {
        private readonly Control _root = new() { Size = SlotSize };
        private readonly Sprite2D _bomb = BombEffects.CreateBomb(BombScale);
        private readonly Label _turns = CreateLabel(BombCenter - new Vector2(25f, 25f), new Vector2(50f, 50f), 30, 12);
        private readonly Label _count = CreateLabel(new Vector2(42f, 13f), new Vector2(38f, 26f), 19, 9);
        private BombPower? _bundle;
        private (BombPower, int Bombs, int Turns, int Damage)? _shown;

        public Slot(Control list)
        {
            _bomb.Position = BombCenter;
            _root.AddChild(_bomb);
            _root.AddChild(_turns);
            _root.AddChild(_count);
            _root.MouseEntered += () =>
            {
                if (_bundle == null) return;
                List<IHoverTip> tips = [KirbyHoverTips.BombBundle(_bundle), HoverTipFactory.FromPower<BurntPower>()];
                NHoverTipSet.CreateAndShow(_root, tips)?.SetGlobalPosition(_root.GlobalPosition + new Vector2(SlotSize.X + 12f, 0f));
            };
            _root.MouseExited += () => NHoverTipSet.Remove(_root);
            list.AddChild(_root);
        }

        public void Update(BombPower bundle, Vector2 position)
        {
            _bundle = bundle;
            _root.Position = position;
            var isLastTurn = bundle.TurnsLeft <= 1;
            _bomb.Frame = (int)(Time.GetTicksMsec() / (isLastTurn ? LastTurnFuseFrameTime : FuseFrameTime) % BombEffects.FuseFrames);

            // It must not get in the way of aiming a card at what's under it
            var isAiming = NTargetManager.Instance.IsInSelection;
            _root.MouseFilter = isAiming ? Control.MouseFilterEnum.Ignore : Control.MouseFilterEnum.Pass;
            var state = (bundle, bundle.Amount, bundle.TurnsLeft, bundle.ExplosionDamage);
            if (isAiming || _shown != state) NHoverTipSet.Remove(_root); // It would still tell the previous numbers
            if (_shown == state) return;

            _shown = state;
            _turns.Text = $"{bundle.TurnsLeft}";
            _turns.AddThemeColorOverride("font_color", isLastTurn ? LastTurn : Normal);
            _count.Text = $"x{bundle.Amount}";
        }

        public void Remove()
        {
            NHoverTipSet.Remove(_root);
            _root.QueueFree();
        }
    }
}
