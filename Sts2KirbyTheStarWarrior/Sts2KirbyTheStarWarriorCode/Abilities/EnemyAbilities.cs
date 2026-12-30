namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Which ability each monster gives (sheet "Enemy Abilities"), by monster ID. Those that aren't here give a random
/// one (<see cref="CopyAbilities.Random"/>).
/// </summary>
public static class EnemyAbilities
{
    public static readonly IReadOnlyDictionary<string, CopyAbility> ByMonster = new Dictionary<string, CopyAbility>
    {
        // Animal
        ["MAWLER"] = CopyAbilities.Animal,
        ["TEST_SUBJECT"] = CopyAbilities.Animal,
        ["TRACKER_RUBY_RAIDER"] = CopyAbilities.Animal,
        ["TUNNELER"] = CopyAbilities.Animal,
        ["TWO_TAILED_RAT"] = CopyAbilities.Animal,
        // Beam
        ["CUBEX_CONSTRUCT"] = CopyAbilities.Beam,
        ["FABRICATOR"] = CopyAbilities.Beam,
        ["KIN_PRIEST"] = CopyAbilities.Beam,
        ["SHRINKER_BEETLE"] = CopyAbilities.Beam,
        ["THE_LOST"] = CopyAbilities.Beam,
        ["TURRET_OPERATOR"] = CopyAbilities.Beam,
        // Bomb
        ["GAS_BOMB"] = CopyAbilities.Bomb,
        ["LIVING_FOG"] = CopyAbilities.Bomb,
        ["MAGI_KNIGHT"] = CopyAbilities.Bomb,
        // Cook
        ["BOWLBUG_EGG"] = CopyAbilities.Cook,
        ["BOWLBUG_NECTAR"] = CopyAbilities.Cook,
        ["SNAPPING_JAXFRUIT"] = CopyAbilities.Cook,
        ["THE_INSATIABLE"] = CopyAbilities.Cook,
        ["TOUGH_EGG"] = CopyAbilities.Cook,
        // Copy
        ["KNOWLEDGE_DEMON"] = CopyAbilities.Copy,
        // Crash
        ["WATERFALL_GIANT"] = CopyAbilities.Crash,
        // Cupid
        ["CROSSBOW_RUBY_RAIDER"] = CopyAbilities.Cupid,
        // Cutter
        ["AXE_RUBY_RAIDER"] = CopyAbilities.Cutter,
        ["EXOSKELETON"] = CopyAbilities.Cutter,
        ["KIN_FOLLOWER"] = CopyAbilities.Cutter,
        ["NIBBIT"] = CopyAbilities.Cutter,
        ["SCROLL_OF_BITING"] = CopyAbilities.Cutter,
        // Fighter
        ["BRUTE_RUBY_RAIDER"] = CopyAbilities.Fighter,
        ["PUNCH_CONSTRUCT"] = CopyAbilities.Fighter,
        ["SEAPUNK"] = CopyAbilities.Fighter,
        // Fire
        ["SOUL_NEXUS"] = CopyAbilities.Fire,
        ["TORCH_HEAD_AMALGAM"] = CopyAbilities.Fire,
        // Ghost
        ["HAUNTED_SHIP"] = CopyAbilities.Ghost,
        ["SOUL_FYSH"] = CopyAbilities.Ghost,
        ["THE_FORGOTTEN"] = CopyAbilities.Ghost,
        // Hammer
        ["AXEBOT"] = CopyAbilities.Hammer,
        ["CRUSHER"] = CopyAbilities.Hammer,
        ["FLAIL_KNIGHT"] = CopyAbilities.Hammer,
        ["GREMLIN_MERC"] = CopyAbilities.Hammer,
        // Jet
        ["ROCKET"] = CopyAbilities.Jet,
        ["SEWER_CLAM"] = CopyAbilities.Jet,
        // Mike
        ["CEREMONIAL_BEAST"] = CopyAbilities.Mike,
        ["NOISEBOT"] = CopyAbilities.Mike,
        ["TERROR_EEL"] = CopyAbilities.Mike,
        // Mirror
        ["EYE_WITH_TEETH"] = CopyAbilities.Mirror,
        ["FOGMOG"] = CopyAbilities.Mirror,
        ["GUARDBOT"] = CopyAbilities.Mirror,
        ["INFESTED_PRISM"] = CopyAbilities.Mirror,
        ["PARAFRIGHT"] = CopyAbilities.Mirror,
        ["THE_OBSCURA"] = CopyAbilities.Mirror,
        // Needle
        ["SPINY_TOAD"] = CopyAbilities.Needle,
        ["TOADPOLE"] = CopyAbilities.Needle,
        // Ninja
        ["ASSASSIN_RUBY_RAIDER"] = CopyAbilities.Ninja,
        ["HUNTER_KILLER"] = CopyAbilities.Ninja,
        ["SNEAKY_GREMLIN"] = CopyAbilities.Ninja,
        // Paint
        ["CORPSE_SLUG"] = CopyAbilities.Paint,
        ["FUZZY_WURM_CRAWLER"] = CopyAbilities.Paint,
        ["INKLET"] = CopyAbilities.Paint,
        ["MYTE"] = CopyAbilities.Paint,
        ["SLUDGE_SPINNER"] = CopyAbilities.Paint,
        ["TWIG_SLIME_M"] = CopyAbilities.Paint,
        ["TWIG_SLIME_S"] = CopyAbilities.Paint,
        ["VANTOM"] = CopyAbilities.Paint,
        // Parasol
        ["FLYCONID"] = CopyAbilities.Parasol,
        ["LEAF_SLIME_M"] = CopyAbilities.Parasol,
        ["LEAF_SLIME_S"] = CopyAbilities.Parasol,
        ["LIVING_SHIELD"] = CopyAbilities.Parasol,
        // Plasma
        ["GLOBE_HEAD"] = CopyAbilities.Plasma,
        ["ZAPBOT"] = CopyAbilities.Plasma,
        // Sleep
        ["LAGAVULIN_MATRIARCH"] = CopyAbilities.Sleep,
        ["SLUMBERING_BEETLE"] = CopyAbilities.Sleep,
        // Stone
        ["BOWLBUG_ROCK"] = CopyAbilities.Stone,
        ["BYGONE_EFFIGY"] = CopyAbilities.Stone,
        ["DEVOTED_SCULPTOR"] = CopyAbilities.Stone,
        ["FOSSIL_STALKER"] = CopyAbilities.Stone,
        // Suplex
        ["CHOMPER"] = CopyAbilities.Suplex,
        ["DECIMILLIPEDE_SEGMENT_BACK"] = CopyAbilities.Suplex,
        ["DECIMILLIPEDE_SEGMENT_FRONT"] = CopyAbilities.Suplex,
        ["DECIMILLIPEDE_SEGMENT_MIDDLE"] = CopyAbilities.Suplex,
        ["FAT_GREMLIN"] = CopyAbilities.Suplex,
        ["SLIMED_BERSERKER"] = CopyAbilities.Suplex,
        ["SLITHERING_STRANGLER"] = CopyAbilities.Suplex,
        // Sword
        ["ENTOMANCER"] = CopyAbilities.Sword,
        ["FROG_KNIGHT"] = CopyAbilities.Sword,
        ["MECHA_KNIGHT"] = CopyAbilities.Sword,
        ["SPECTRAL_KNIGHT"] = CopyAbilities.Sword,
        ["STABBOT"] = CopyAbilities.Sword,
        // U.F.O.
        ["AEONGLASS"] = CopyAbilities.Ufo,
        // Wheel
        ["LOUSE_PROGENITOR"] = CopyAbilities.Wheel,
        ["SKULKING_COLONY"] = CopyAbilities.Wheel,
        // Wing
        ["BYRDONIS"] = CopyAbilities.Wing,
        ["CALCIFIED_CULTIST"] = CopyAbilities.Wing,
        ["DAMP_CULTIST"] = CopyAbilities.Wing,
        ["OVICOPTER"] = CopyAbilities.Wing,
        ["OWL_MAGISTRATE"] = CopyAbilities.Wing,
        ["THIEVING_HOPPER"] = CopyAbilities.Wing,
        // Yo-Yo
        ["BOWLBUG_SILK"] = CopyAbilities.YoYo,
        ["PHANTASMAL_GARDENER"] = CopyAbilities.YoYo,
        ["PHROG_PARASITE"] = CopyAbilities.YoYo,
        ["QUEEN"] = CopyAbilities.YoYo,
        ["VINE_SHAMBLER"] = CopyAbilities.YoYo,
        ["WRIGGLER"] = CopyAbilities.YoYo,
        // Copen and Gunvolt's superbosses (sheet "Character Abilities")
        ["STSGUNVOLTCOPEN-ASIMOV"] = CopyAbilities.AzurePlasma,
        ["STSGUNVOLTCOPEN-NOVA"] = CopyAbilities.AzurePlasma,
        // Shion the Bruiser's enemies: Abby in Shadow Resurgence (not the pet), and the Procuror
        ["SHIONTHEBRUISER-SHADOW_ABBY"] = CopyAbilities.Cutter,
        ["SHIONTHEBRUISER-TRIXIE"] = CopyAbilities.Mirror,
    };
}
