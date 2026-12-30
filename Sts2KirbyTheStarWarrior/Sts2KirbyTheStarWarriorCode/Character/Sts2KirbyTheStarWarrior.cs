using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Relics;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Character;

public class Sts2KirbyTheStarWarrior : PlaceholderCharacterModel
{
    public const string CharacterId = "Sts2KirbyTheStarWarrior";

    public static readonly Color Color = new("d74894");

    /// <summary>Behind text and lines in <see cref="Color"/>.</summary>
    public static readonly Color OutlineColor = new("5c1038");

    /// <summary>What has no art of Kirby's own yet (hands, sounds, card trail): the pinkest character's.</summary>
    public override string PlaceholderID => "necrobinder";

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 60;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeKirby>(),
        ModelDb.Card<StrikeKirby>(),
        ModelDb.Card<StrikeKirby>(),
        ModelDb.Card<StrikeKirby>(),
        ModelDb.Card<DefendKirby>(),
        ModelDb.Card<DefendKirby>(),
        ModelDb.Card<DefendKirby>(),
        ModelDb.Card<DefendKirby>(),
        ModelDb.Card<Inhale>(),
        ModelDb.Card<SlideKick>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<WrapStar>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<Sts2KirbyTheStarWarriorCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<Sts2KirbyTheStarWarriorRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<Sts2KirbyTheStarWarriorPotionPool>();

    // ── Visuals (images and scenes/bodies made by tools/build_assets.py; KirbyBody switches them) ──

    public override NCreatureVisuals CreateCustomVisuals() =>
        NodeFactory<NCreatureVisuals>.CreateFromScene(ScenePath("kirby_character"));

    public override string CustomMerchantAnimPath => ScenePath("kirby_merchant");
    public override string CustomRestSiteAnimPath => ScenePath("kirby_rest");
    public override string CustomEnergyCounterPath => ScenePath("kirby_energy");
    public override string CustomCharacterSelectBg => ScenePath("char_select_bg_kirby");

    public override string CustomCharacterSelectTransitionPath => VacuumTransition.MaterialPath;

    private static string ScenePath(string name) => $"{MainFile.ResPath}/scenes/{name}.tscn";

    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_kirby.png".CharacterUiPath();
    public override string CustomIconOutlineTexturePath => "character_icon_kirby_outline.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_kirby.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_kirby_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => CustomIconTexturePath;

    // ── Colours ──

    public override Color DreadNameColor => new(Color, 0.75f); // Same opacity as the base characters'
    public override Color DialogueColor => Color;
    public override VfxColor SpeechBubbleColor => VfxColor.Necrobinder; // Fixed list: the pink one
    public override Color EnergyLabelOutlineColor => OutlineColor;
    public override Color MapDrawingColor => Color;
    public override Color RemoteTargetingLineColor => Color;
    public override Color RemoteTargetingLineOutline => OutlineColor;
}
