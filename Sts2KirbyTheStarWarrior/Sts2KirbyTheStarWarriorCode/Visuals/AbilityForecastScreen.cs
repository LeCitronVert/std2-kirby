using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.Capstones;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// The deck's Ability cards, each next to what an ability would change it into. When several cards are possible, they're
/// shown one after the other. Opens like the deck screen (back button or Escape to close).
/// </summary>
public partial class AbilityForecastScreen : Control, ICapstoneScreen
{
    private const string BackButtonPath = "res://scenes/ui/back_button.tscn";
    private const string ArrowPath = "res://images/ui/cards/upgrade_preview/upgrade_arrow.png";
    private const string FontPath = "res://themes/kreon_bold_glyph_space_one.tres";

    private const float CardScale = 0.7f;
    private const float ArrowWidth = 80f;
    private const float CaptionHeight = 60f;
    private const double SecondsPerOption = 0.8;

    private static readonly Vector2 CardSize = NCard.defaultSize * CardScale;

    public NetScreenType ScreenType => NetScreenType.SimpleCardsView;
    public bool UseSharedBackstop => true;
    public Control? DefaultFocusedControl => null;

    public static void Open(Player player, CopyAbility ability)
    {
        if (NCapstoneContainer.Instance is not { InUse: false } container) return;
        var screen = new AbilityForecastScreen { Name = "KirbyAbilityForecast" };
        screen.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        container.Open(screen); // In the tree first: the cards need it
        screen.Fill(ability, AbilityForecast.For(player, ability));
    }

    public void AfterCapstoneOpened()
    {
    }

    public void AfterCapstoneClosed()
    {
        Visible = false;
        QueueFree();
    }

    private void Fill(CopyAbility ability, IReadOnlyList<AbilityForecast> forecasts)
    {
        var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        AddChild(scroll);
        scroll.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        scroll.OffsetTop = 90f; // Under the top bar

        var column = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        column.AddThemeConstantOverride("separation", 24);
        scroll.AddChild(column);
        var title = Text(Line(forecasts.Count > 0 ? "TITLE" : "EMPTY", ("Ability", ability.Name)), 36);
        title.CustomMinimumSize = new Vector2(0f, 80f);
        column.AddChild(title);

        var grid = new HFlowContainer { Alignment = FlowContainer.AlignmentMode.Center };
        grid.AddThemeConstantOverride("h_separation", 60);
        grid.AddThemeConstantOverride("v_separation", 30);
        column.AddChild(grid);
        foreach (var forecast in forecasts) AddPair(grid, ability, forecast);

        var back = GD.Load<PackedScene>(BackButtonPath).Instantiate<NBackButton>();
        AddChild(back);
        back.Connect(NClickableControl.SignalName.Released,
            Callable.From<NButton>(_ => NCapstoneContainer.Instance?.Close()));
        back.Enable();
    }

    /// <summary>Card, arrow, what it becomes, with a caption under each card.</summary>
    private static void AddPair(Node grid, CopyAbility ability, AbilityForecast forecast)
    {
        var pair = new Control
        {
            CustomMinimumSize = new Vector2(CardSize.X * 2f + ArrowWidth, CardSize.Y + CaptionHeight),
            MouseFilter = MouseFilterEnum.Pass,
        };
        grid.AddChild(pair);
        AddCard(pair, forecast.Card, PileType.Deck, 0f);
        AddCaption(pair, forecast.Count > 1 ? Line("COPIES", ("Count", forecast.Count)) : "", 0f);

        const float arrowSize = ArrowWidth * 0.7f;
        pair.AddChild(new TextureRect
        {
            Texture = GD.Load<Texture2D>(ArrowPath),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            Position = new Vector2(CardSize.X + (ArrowWidth - arrowSize) * 0.5f, (CardSize.Y - arrowSize) * 0.5f),
            Size = new Vector2(arrowSize, arrowSize),
            MouseFilter = MouseFilterEnum.Ignore,
        });

        var left = CardSize.X + ArrowWidth;
        AddCaption(pair, Caption(ability, forecast), left);
        var options = forecast.Options;
        if (options.Count == 0)
        {
            AddCard(pair, forecast.Card, PileType.Deck, left);
            return;
        }

        // Which one shows first is only cosmetic: Godot's own random numbers, never the run's
        var shown = (int)(GD.Randi() % (uint)options.Count);
        var holder = AddCard(pair, forecast.Preview(options[shown]), PileType.None, left);
        if (options.Count == 1) return;
        holder.Hitbox.MouseFilter = MouseFilterEnum.Ignore; // Its tooltips would be about a card that's gone
        var timer = new Godot.Timer { WaitTime = SecondsPerOption, Autostart = true };
        timer.Timeout += () =>
        {
            shown = (shown + 1) % options.Count;
            holder.ReassignToCard(forecast.Preview(options[shown]), PileType.None, null, ModelVisibility.Visible);
        };
        pair.AddChild(timer);
    }

    private static string Caption(CopyAbility ability, AbilityForecast forecast)
    {
        if (forecast.Options.Count == 0) return Line("UNCHANGED");
        if (!forecast.IsRandom) return forecast.Options.Count > 1 ? Line("ONE_OF", ("Count", forecast.Options.Count)) : "";
        return ability.Character is { } character
            ? Line("RANDOM_CHARACTER", ("Character", character.Title.GetFormattedText()))
            : Line("RANDOM_ANY");
    }

    private static NPreviewCardHolder AddCard(Node pair, CardModel card, PileType pile, float left)
    {
        var holder = NPreviewCardHolder.Create(NCard.Create(card)!, showHoverTips: true, scaleOnHover: false)!;
        pair.AddChild(holder);
        holder.FocusMode = FocusModeEnum.None;
        holder.Hitbox.MouseFilter = MouseFilterEnum.Pass; // Lets the wheel scroll the screen
        holder.SetCardScale(Vector2.One * CardScale);
        holder.Position = new Vector2(left, 0f) + CardSize * 0.5f; // Cards are placed by their center
        holder.CardNode!.UpdateVisuals(pile, CardPreviewMode.Normal);
        return holder;
    }

    private static void AddCaption(Node pair, string text, float left)
    {
        var label = Text(text, 22);
        label.Position = new Vector2(left - ArrowWidth * 0.4f, CardSize.Y + 6f);
        label.Size = new Vector2(CardSize.X + ArrowWidth * 0.8f, CaptionHeight - 6f);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.VerticalAlignment = VerticalAlignment.Top;
        pair.AddChild(label);
    }

    private static Label Text(string text, int size)
    {
        var label = new Label
        {
            Text = text,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        label.AddThemeFontOverride("font", GD.Load<Font>(FontPath));
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeConstantOverride("outline_size", 10);
        label.AddThemeColorOverride("font_outline_color", new Color(0f, 0f, 0f, 0.5f));
        return label;
    }

    private static string Line(string key, params (string Name, object Value)[] variables)
    {
        var line = new LocString("static_hover_tips", $"STS2KIRBYTHESTARWARRIOR-FORECAST_{key}.title");
        foreach (var (name, value) in variables) line.AddObj(name, value);
        return line.GetFormattedText();
    }
}
