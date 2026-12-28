using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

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
