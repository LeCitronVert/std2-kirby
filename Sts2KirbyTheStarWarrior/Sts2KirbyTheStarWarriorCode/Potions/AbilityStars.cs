using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>
/// One Ability Star per Copy Ability: the game saves a potion as its class only. A new ability needs
/// one here, and its texts in potions.json.
/// </summary>
public static class AbilityStars
{
    /// <summary>The potion that gives that ability.</summary>
    public static AbilityStarPotion? Of(CopyAbility ability) =>
        ModelDb.AllPotions.OfType<AbilityStarPotion>().FirstOrDefault(star => star.Ability == ability);

    public sealed class AnimalAbilityStar() : AbilityStarPotion(CopyAbilities.Animal);
    public sealed class BeamAbilityStar() : AbilityStarPotion(CopyAbilities.Beam);
    public sealed class BombAbilityStar() : AbilityStarPotion(CopyAbilities.Bomb);
    public sealed class CookAbilityStar() : AbilityStarPotion(CopyAbilities.Cook);
    public sealed class CopyAbilityStar() : AbilityStarPotion(CopyAbilities.Copy);
    public sealed class CrashAbilityStar() : AbilityStarPotion(CopyAbilities.Crash);
    public sealed class CupidAbilityStar() : AbilityStarPotion(CopyAbilities.Cupid);
    public sealed class CutterAbilityStar() : AbilityStarPotion(CopyAbilities.Cutter);
    public sealed class FighterAbilityStar() : AbilityStarPotion(CopyAbilities.Fighter);
    public sealed class FireAbilityStar() : AbilityStarPotion(CopyAbilities.Fire);
    public sealed class GhostAbilityStar() : AbilityStarPotion(CopyAbilities.Ghost);
    public sealed class HammerAbilityStar() : AbilityStarPotion(CopyAbilities.Hammer);
    public sealed class JetAbilityStar() : AbilityStarPotion(CopyAbilities.Jet);
    public sealed class MetalAbilityStar() : AbilityStarPotion(CopyAbilities.Metal);
    public sealed class MikeAbilityStar() : AbilityStarPotion(CopyAbilities.Mike);
    public sealed class MirrorAbilityStar() : AbilityStarPotion(CopyAbilities.Mirror);
    public sealed class NeedleAbilityStar() : AbilityStarPotion(CopyAbilities.Needle);
    public sealed class NinjaAbilityStar() : AbilityStarPotion(CopyAbilities.Ninja);
    public sealed class PaintAbilityStar() : AbilityStarPotion(CopyAbilities.Paint);
    public sealed class ParasolAbilityStar() : AbilityStarPotion(CopyAbilities.Parasol);
    public sealed class PlasmaAbilityStar() : AbilityStarPotion(CopyAbilities.Plasma);
    public sealed class SleepAbilityStar() : AbilityStarPotion(CopyAbilities.Sleep);
    public sealed class StoneAbilityStar() : AbilityStarPotion(CopyAbilities.Stone);
    public sealed class SuplexAbilityStar() : AbilityStarPotion(CopyAbilities.Suplex);
    public sealed class SwordAbilityStar() : AbilityStarPotion(CopyAbilities.Sword);
    public sealed class UfoAbilityStar() : AbilityStarPotion(CopyAbilities.Ufo);
    public sealed class WheelAbilityStar() : AbilityStarPotion(CopyAbilities.Wheel);
    public sealed class WingAbilityStar() : AbilityStarPotion(CopyAbilities.Wing);
    public sealed class YoYoAbilityStar() : AbilityStarPotion(CopyAbilities.YoYo);
    public sealed class DemonSwordAbilityStar() : AbilityStarPotion(CopyAbilities.DemonSword);
    public sealed class PoisonNinjaAbilityStar() : AbilityStarPotion(CopyAbilities.PoisonNinja);
    public sealed class StarryUfoAbilityStar() : AbilityStarPotion(CopyAbilities.StarryUfo);
    public sealed class ErrorBeamAbilityStar() : AbilityStarPotion(CopyAbilities.ErrorBeam);
    public sealed class BoneSuplexAbilityStar() : AbilityStarPotion(CopyAbilities.BoneSuplex);
    public sealed class FoolishCupidAbilityStar() : AbilityStarPotion(CopyAbilities.FoolishCupid);
    public sealed class DragonFighterAbilityStar() : AbilityStarPotion(CopyAbilities.DragonFighter);
    public sealed class SillyPaintAbilityStar() : AbilityStarPotion(CopyAbilities.SillyPaint);
    public sealed class BloodNinjaAbilityStar() : AbilityStarPotion(CopyAbilities.BloodNinja);
    public sealed class SpireUfoAbilityStar() : AbilityStarPotion(CopyAbilities.SpireUfo);
    public sealed class AzurePlasmaAbilityStar() : AbilityStarPotion(CopyAbilities.AzurePlasma);
    public sealed class CyborgMetalAbilityStar() : AbilityStarPotion(CopyAbilities.CyborgMetal);
    public sealed class DragonSwordAbilityStar() : AbilityStarPotion(CopyAbilities.DragonSword);
}
