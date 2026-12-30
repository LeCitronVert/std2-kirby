using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

public static class KirbyHoverTips
{
    /// <summary>Explains what Copy Abilities are in general.</summary>
    public static IHoverTip CopyAbility => new HoverTip(
        new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-COPY_ABILITY.title"),
        new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-COPY_ABILITY.description"));

    /// <summary>What Spitting attacks are.</summary>
    public static IHoverTip Spitting => new HoverTip(
        new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-SPITTING.title"),
        new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-SPITTING.description"));

    /// <summary>What Boomerang does.</summary>
    public static IHoverTip Boomerang => new HoverTip(
        new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-BOOMERANG.title"),
        new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-BOOMERANG.description"));

    /// <summary>What "Bomb X" and unused Bombs do.</summary>
    public static IHoverTip Bomb => new HoverTip(
        new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-BOMB.title"),
        new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-BOMB.description"));

    /// <summary>What a bundle of bombs is about to do, on its icon.</summary>
    public static IHoverTip BombBundle(BombPower bundle)
    {
        var description = new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-BOMB_BUNDLE.description");
        description.Add("Bombs", bundle.Amount);
        description.Add("Turns", bundle.TurnsLeft);
        description.Add("Damage", bundle.ExplosionDamage);
        return new HoverTip(new LocString("static_hover_tips", "STS2KIRBYTHESTARWARRIOR-BOMB_BUNDLE.title"), description);
    }

    /// <summary>Which ability a creature gives, on the icon above it.</summary>
    public static IHoverTip Gives(CopyAbility? ability)
    {
        var key = "STS2KIRBYTHESTARWARRIOR-GIVES_"
                  + (ability == null ? "NO_ABILITY" : ability == CopyAbilities.Random ? "RANDOM_ABILITY" : "ABILITY");
        var title = new LocString("static_hover_tips", key + ".title");
        var description = new LocString("static_hover_tips", key + ".description");
        if (ability != null && ability != CopyAbilities.Random)
        {
            title.Add("Ability", ability.Name);
            description.Add("Ability", ability.Name);
        }
        return new HoverTip(title, description);
    }
}
