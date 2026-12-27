using Godot;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CardLibrary;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

/// <summary>
/// Compendium: "Copy Ability selection" list under the card pools, showing the cards an ability gives.
/// It drives a hidden pool toggle, so the game treats it like any pool: picking one deselects the others, and the type,
/// rarity, cost and search filters still apply.
/// </summary>
public class AbilityCardFilter
{
    private const string TogglePath = "res://scenes/screens/card_library/library_pool_toggle.tscn";
    private const string FontPath = "res://themes/kreon_bold_glyph_space_one.tres";

    private readonly OptionButton _list;
    private readonly NCardPoolFilter _toggle;
    private HashSet<ModelId> _shown = [];

    public AbilityCardFilter(NCardLibrary library, Dictionary<NCardPoolFilter, Func<CardModel, bool>> poolFilters)
    {
        var pools = poolFilters.Keys.First().GetParent();
        var sidebar = pools.GetParent();

        _toggle = GD.Load<PackedScene>(TogglePath).Instantiate<NCardPoolFilter>();
        _toggle.Visible = false;
        sidebar.AddChild(_toggle);
        _toggle.Connect(NCardPoolFilter.SignalName.Toggled,
            new Callable(library, NCardLibrary.MethodName.UpdateCardPoolFilter));
        poolFilters.Add(_toggle, card => _shown.Contains(card.Id));

        var abilities = CopyAbilities.All.OrderBy(a => a.Name, StringComparer.CurrentCulture).ToList();
        _list = MakeList(abilities);
        sidebar.AddChild(_list);
        sidebar.MoveChild(_list, pools.GetIndex() + 1);
        _list.ItemSelected += index =>
        {
            _shown = index == 0 ? [] : abilities[(int)index - 1].AllCards().Select(c => c.Id).ToHashSet();
            _toggle.IsSelected = index != 0;
            _toggle.EmitSignal(NCardPoolFilter.SignalName.Toggled, _toggle);
        };
    }

    /// <summary>Another pool was picked, or the screen was reopened: back to the button's title.</summary>
    public void Refresh()
    {
        if (!_toggle.IsSelected) _list.Select(0);
    }

    private static OptionButton MakeList(List<CopyAbility> abilities)
    {
        var list = new OptionButton
        {
            Name = "KirbyAbilityFilter",
            CustomMinimumSize = new Vector2(0f, 44f),
            FitToLongestItem = false,
            ClipText = true,
        };
        var popup = list.GetPopup();
        popup.MaxSize = new Vector2I(600, 760); // It scrolls
        var font = GD.Load<Font>(FontPath);
        list.AddThemeFontOverride("font", font);
        list.AddThemeFontSizeOverride("font_size", 20);
        list.AddThemeConstantOverride("icon_max_width", 32);
        popup.AddThemeFontOverride("font", font);
        popup.AddThemeFontSizeOverride("font_size", 22);

        list.AddItem(new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-ABILITY_FILTER.title")
            .GetFormattedText());
        foreach (var ability in abilities)
        {
            list.AddIconItem(GD.Load<Texture2D>(ability.IconPath), $"{ability.Name} ({ability.AllCards().Count})");
            popup.SetItemIconMaxWidth(popup.ItemCount - 1, 32);
        }
        list.Select(0);
        return list;
    }
}
