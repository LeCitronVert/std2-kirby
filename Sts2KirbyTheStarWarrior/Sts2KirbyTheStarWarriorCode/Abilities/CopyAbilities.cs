using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// Every Copy Ability, and which one a creature gives. Enemies: <see cref="EnemyAbilities"/>. Characters: their own
/// ability, or an automatic one made from their card pool (<see cref="AutomaticAbility"/>) when they have none.
/// </summary>
public static class CopyAbilities
{
    private const string CopenGunvoltId = "STSGUNVOLTCOPEN-COPEN_GUNVOLT";

    // ── Abilities given by enemies (Metal is only the base of Cyborg Metal) ──
    public static readonly CopyAbility Animal = new("ANIMAL")
    {
        Unchanged = [AbilitySlot.OtherAttack],
        Cards =
        {
            [AbilitySlot.Strike] = "STS2KIRBYTHESTARWARRIOR-ANIMAL_STRIKE",
            [AbilitySlot.Defend] = "STS2KIRBYTHESTARWARRIOR-DIG",
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-DRILL_ATTACK",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-HYPER_DRILL",
            [AbilitySlot.AbilityAttack] = "STS2KIRBYTHESTARWARRIOR-SCRATCH",
            [AbilitySlot.AbilitySkill] = "STS2KIRBYTHESTARWARRIOR-ANIMAL_STRENGTH",
            [AbilitySlot.AbilityPower] = "STS2KIRBYTHESTARWARRIOR-ANIMAL_STRENGTH",
            [AbilitySlot.OtherSkill] = "STS2KIRBYTHESTARWARRIOR-ANIMAL_STRENGTH",
            [AbilitySlot.OtherPower] = "STS2KIRBYTHESTARWARRIOR-ANIMAL_STRENGTH",
        },
    };
    public static readonly CopyAbility Beam = new("BEAM")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "STS2KIRBYTHESTARWARRIOR-BEAM_STRIKE",
            [AbilitySlot.Defend] = "STS2KIRBYTHESTARWARRIOR-CAPTURE_BEAM",
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-BEAM_CHARGE",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-ULTRA_CHARGE",
            [AbilitySlot.AbilityAttack] = "STS2KIRBYTHESTARWARRIOR-BEAM_REVOLUTION",
            [AbilitySlot.AbilitySkill] = "STS2KIRBYTHESTARWARRIOR-CYCLE_BEAM",
            [AbilitySlot.AbilityPower] = "STS2KIRBYTHESTARWARRIOR-FLARE_BEAM",
            [AbilitySlot.OtherAttack] = "STS2KIRBYTHESTARWARRIOR-BEAM_BLAST",
            [AbilitySlot.OtherSkill] = "STS2KIRBYTHESTARWARRIOR-WAVE_BEAM",
            [AbilitySlot.OtherPower] = "STS2KIRBYTHESTARWARRIOR-BEAM_WHIP",
        },
    };
    public static readonly CopyAbility Bomb = new("BOMB")
    {
        Unchanged = [AbilitySlot.Defend],
        Cards =
        {
            [AbilitySlot.Strike] = "STS2KIRBYTHESTARWARRIOR-BOMB_THROW",
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-STOCK_UP",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-BONUS_BOMBS",
            [AbilitySlot.AbilityAttack] = "STS2KIRBYTHESTARWARRIOR-BOMB_BOWL",
            [AbilitySlot.AbilitySkill] = "STS2KIRBYTHESTARWARRIOR-BOMBS_AWAY",
            [AbilitySlot.AbilityPower] = "STS2KIRBYTHESTARWARRIOR-LONGER_FUSE",
            [AbilitySlot.OtherAttack] = "STS2KIRBYTHESTARWARRIOR-CHAIN_BOMB",
            [AbilitySlot.OtherSkill] = "STS2KIRBYTHESTARWARRIOR-STOCK_UP",
            [AbilitySlot.OtherPower] = "STS2KIRBYTHESTARWARRIOR-BEAUTIFUL_FIREWORKS",
        },
    };
    public static readonly CopyAbility Cook = new("COOK")
    {
        Unchanged =
        [
            AbilitySlot.Strike, AbilitySlot.Defend, AbilitySlot.AbilityAttack, AbilitySlot.AbilitySkill, AbilitySlot.AbilityPower,
            AbilitySlot.OtherAttack, AbilitySlot.OtherSkill, AbilitySlot.OtherPower,
        ],
        Cards =
        {
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-COOK",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-COOK_AND_TAKEOUT",
        },
    };
    public static readonly CopyAbility Copy = new("COPY");
    public static readonly CopyAbility Crash = new("CRASH");
    public static readonly CopyAbility Cupid = new("CUPID");
    public static readonly CopyAbility Cutter = new("CUTTER")
    {
        Unchanged = [AbilitySlot.Defend],
        Cards =
        {
            [AbilitySlot.Strike] = "STS2KIRBYTHESTARWARRIOR-CUTTER_STRIKE",
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-CUTTER_BOOMERANG",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-HYPER_BOOMERANG",
            [AbilitySlot.AbilityAttack] = "STS2KIRBYTHESTARWARRIOR-CUTTER_DASH",
            [AbilitySlot.AbilitySkill] = "STS2KIRBYTHESTARWARRIOR-REVV_UP",
            [AbilitySlot.AbilityPower] = "STS2KIRBYTHESTARWARRIOR-SWEEP_CUTTER",
            [AbilitySlot.OtherAttack] = "STS2KIRBYTHESTARWARRIOR-SHARP_CUTTER",
            [AbilitySlot.OtherSkill] = "STS2KIRBYTHESTARWARRIOR-MINCE_MEAT",
            [AbilitySlot.OtherPower] = "STS2KIRBYTHESTARWARRIOR-CLEAVING_CUTTER",
        },
    };
    public static readonly CopyAbility Fighter = new("FIGHTER")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "STS2KIRBYTHESTARWARRIOR-SMASH_PUNCH",
            [AbilitySlot.Defend] = "STS2KIRBYTHESTARWARRIOR-FOE_GRAB",
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-FORCE_BLAST",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-GIGA_FORCE_BLAST",
            [AbilitySlot.AbilityAttack] = "STS2KIRBYTHESTARWARRIOR-MEGA_FORCE_BLAST",
            [AbilitySlot.AbilitySkill] = "STS2KIRBYTHESTARWARRIOR-SOMERSAULT_KICK",
            [AbilitySlot.AbilityPower] = "STS2KIRBYTHESTARWARRIOR-FIGHTERS_GRIT",
            [AbilitySlot.OtherAttack] = "STS2KIRBYTHESTARWARRIOR-RISING_BREAK",
            [AbilitySlot.OtherSkill] = "STS2KIRBYTHESTARWARRIOR-JUDO_THROW",
            [AbilitySlot.OtherPower] = "STS2KIRBYTHESTARWARRIOR-STAR_POWER",
        },
    };
    public static readonly CopyAbility Fire = new("FIRE");
    public static readonly CopyAbility Ghost = new("GHOST");
    public static readonly CopyAbility Hammer = new("HAMMER");
    public static readonly CopyAbility Jet = new("JET");
    public static readonly CopyAbility Metal = new("METAL");
    public static readonly CopyAbility Mike = new("MIKE");
    public static readonly CopyAbility Mirror = new("MIRROR");
    public static readonly CopyAbility Needle = new("NEEDLE")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "STS2KIRBYTHESTARWARRIOR-NEEDLE_CHARGE",
            [AbilitySlot.Defend] = "STS2KIRBYTHESTARWARRIOR-NEEDLE_DEFEND",
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-HYPER_NEEDLE",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-NEEDLE_BURST",
            [AbilitySlot.AbilityAttack] = "STS2KIRBYTHESTARWARRIOR-ROLLING_NEEDLE",
            [AbilitySlot.AbilitySkill] = "STS2KIRBYTHESTARWARRIOR-NEEDLE_GUARD",
            [AbilitySlot.AbilityPower] = "STS2KIRBYTHESTARWARRIOR-COUNTING_NEEDLES",
            [AbilitySlot.OtherAttack] = "STS2KIRBYTHESTARWARRIOR-FALLING_SPINE",
            [AbilitySlot.OtherSkill] = "STS2KIRBYTHESTARWARRIOR-NEEDLE_CHARGE",
            [AbilitySlot.OtherPower] = "STS2KIRBYTHESTARWARRIOR-WALL_STICK",
        },
    };
    public static readonly CopyAbility Ninja = new("NINJA");
    public static readonly CopyAbility Paint = new("PAINT")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "STS2KIRBYTHESTARWARRIOR-PAINT_CHARGE",
            [AbilitySlot.Defend] = "STS2KIRBYTHESTARWARRIOR-PAINT_CHARGE",
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-PAINT_BLAST",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-PAINT_BLAST",
            [AbilitySlot.AbilityAttack] = "STS2KIRBYTHESTARWARRIOR-PAINT_CHARGE",
            [AbilitySlot.AbilitySkill] = "STS2KIRBYTHESTARWARRIOR-PAINT_CHARGE",
            [AbilitySlot.AbilityPower] = "STS2KIRBYTHESTARWARRIOR-PAINT_CHARGE",
            [AbilitySlot.OtherAttack] = "STS2KIRBYTHESTARWARRIOR-PAINT_CHARGE",
            [AbilitySlot.OtherSkill] = "STS2KIRBYTHESTARWARRIOR-PAINT_CHARGE",
            [AbilitySlot.OtherPower] = "STS2KIRBYTHESTARWARRIOR-PAINT_CHARGE",
        },
    };
    public static readonly CopyAbility Parasol = new("PARASOL");
    public static readonly CopyAbility Plasma = new("PLASMA");
    public static readonly CopyAbility Sleep = new("SLEEP");
    public static readonly CopyAbility Stone = new("STONE")
    {
        Unchanged = [AbilitySlot.Strike, AbilitySlot.AbilityAttack, AbilitySlot.OtherAttack],
        Cards =
        {
            [AbilitySlot.Defend] = "STS2KIRBYTHESTARWARRIOR-STONE_DEFEND",
            [AbilitySlot.Inhale] = "STS2KIRBYTHESTARWARRIOR-STONE_UPPERCUT",
            [AbilitySlot.HypernovaInhale] = "STS2KIRBYTHESTARWARRIOR-MIGHTY_UPPERCUT",
            [AbilitySlot.AbilitySkill] = "STS2KIRBYTHESTARWARRIOR-STONE_SCULPTURE",
            [AbilitySlot.AbilityPower] = "STS2KIRBYTHESTARWARRIOR-HARD_AS_STONE",
            [AbilitySlot.OtherSkill] = "STS2KIRBYTHESTARWARRIOR-TURBO_STONE",
            [AbilitySlot.OtherPower] = "STS2KIRBYTHESTARWARRIOR-HARD_AS_STONE",
        },
    };
    public static readonly CopyAbility Suplex = new("SUPLEX");
    public static readonly CopyAbility Sword = new("SWORD");
    public static readonly CopyAbility Ufo = new("UFO");
    public static readonly CopyAbility Wheel = new("WHEEL");
    public static readonly CopyAbility Wing = new("WING");
    public static readonly CopyAbility YoYo = new("YO_YO");

    /// <summary>"?": what enemies without an ability of their own give. Kirby never has it: see <see cref="Roll"/>.</summary>
    public static readonly CopyAbility Random = new("RANDOM");

    /// <summary>Only from the card of that name, for a while: never rolled, saved or listed.</summary>
    public static readonly CopyAbility WheelieRider = new("WHEELIE_RIDER", Wheel);

    // ── Characters' abilities: own cards, else those of the ability they're based on, else random ones of the character ──
    public static readonly CopyAbility DemonSword = new("DEMON_SWORD", Sword, "IRONCLAD")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "POMMEL_STRIKE",
            [AbilitySlot.Defend] = "ARMAMENTS",
            [AbilitySlot.Inhale] = "BASH",
            [AbilitySlot.HypernovaInhale] = "BREAK",
            [AbilitySlot.AbilityAttack] = "MANGLE",
            [AbilitySlot.AbilitySkill] = "BRAND",
            [AbilitySlot.AbilityPower] = "HELLRAISER",
            [AbilitySlot.OtherAttack] = "ASHEN_STRIKE",
            [AbilitySlot.OtherSkill] = "HAVOC",
            [AbilitySlot.OtherPower] = "INFLAME",
        },
    };
    public static readonly CopyAbility PoisonNinja = new("POISON_NINJA", Ninja, "SILENT")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "POISONED_STAB",
            [AbilitySlot.Defend] = "CLOAK_AND_DAGGER",
            [AbilitySlot.Inhale] = "NEUTRALIZE",
            [AbilitySlot.HypernovaInhale] = "SUPPRESS",
            [AbilitySlot.AbilityAttack] = "SUCKER_PUNCH",
            [AbilitySlot.AbilitySkill] = "LEG_SWEEP",
            [AbilitySlot.AbilityPower] = "ENVENOM",
            [AbilitySlot.OtherAttack] = "DAGGER_SPRAY",
            [AbilitySlot.OtherSkill] = "HAZE",
            [AbilitySlot.OtherPower] = "ACCELERANT",
        },
    };
    public static readonly CopyAbility StarryUfo = new("STARRY_UFO", Ufo, "REGENT")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "SOLAR_STRIKE",
            [AbilitySlot.Defend] = "GATHER_LIGHT",
            [AbilitySlot.Inhale] = "FALLING_STAR",
            [AbilitySlot.HypernovaInhale] = "METEOR_SHOWER",
            [AbilitySlot.AbilityAttack] = "STARDUST",
            [AbilitySlot.AbilitySkill] = "BIG_BANG",
            [AbilitySlot.AbilityPower] = "BLACK_HOLE",
            [AbilitySlot.OtherAttack] = "CRESCENT_SPEAR",
            [AbilitySlot.OtherSkill] = "CLOAK_OF_STARS",
            [AbilitySlot.OtherPower] = "CHILD_OF_THE_STARS",
        },
    };
    public static readonly CopyAbility ErrorBeam = new("ERROR_BEAM", Beam, "DEFECT")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "TESLA_COIL",
            [AbilitySlot.Defend] = "CHARGE_BATTERY",
            [AbilitySlot.Inhale] = "DUALCAST",
            [AbilitySlot.HypernovaInhale] = "QUADCAST",
            [AbilitySlot.AbilityAttack] = "VOLTAIC",
            [AbilitySlot.AbilitySkill] = "TEMPEST",
            [AbilitySlot.AbilityPower] = "RAINBOW",
            [AbilitySlot.OtherAttack] = "HYPERBEAM",
            [AbilitySlot.OtherSkill] = "LIGHTNING_ROD",
            [AbilitySlot.OtherPower] = "THUNDER",
        },
    };
    public static readonly CopyAbility BoneSuplex = new("BONE_SUPLEX", Suplex, "NECROBINDER")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "FLATTEN",
            [AbilitySlot.Defend] = "AFTERLIFE",
            [AbilitySlot.Inhale] = "UNLEASH",
            [AbilitySlot.HypernovaInhale] = "PROTECTOR",
            [AbilitySlot.AbilityAttack] = "SQUEEZE",
            [AbilitySlot.AbilitySkill] = "SPUR",
            [AbilitySlot.AbilityPower] = "NECRO_MASTERY",
            [AbilitySlot.OtherAttack] = "SIC_EM",
            [AbilitySlot.OtherSkill] = "DIRGE",
            [AbilitySlot.OtherPower] = "CALCIFY",
        },
    };
    public static readonly CopyAbility FoolishCupid = new("FOOLISH_CUPID", Cupid, "FOOL")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "SORROWFUL_STRIKE",
            [AbilitySlot.Defend] = "CHO_READY",
            [AbilitySlot.Inhale] = "FOOLISH_SHOT",
            [AbilitySlot.HypernovaInhale] = "DIVINE_SHOT",
            [AbilitySlot.AbilityAttack] = "REPEAT_SHOT",
            [AbilitySlot.AbilitySkill] = "CHO_KI",
            [AbilitySlot.AbilityPower] = "HONING",
            [AbilitySlot.OtherAttack] = "PUNCH_OF_JOY",
            [AbilitySlot.OtherSkill] = "DEEP_STRETCH",
            [AbilitySlot.OtherPower] = "ARCHERY",
        },
    };
    public static readonly CopyAbility DragonFighter = new("DRAGON_FIGHTER", Fighter, "SHIONTHEBRUISER-SHION_THE_BRUISER")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "SHIONTHEBRUISER-SHION_DRAGON_STRIKE",
            [AbilitySlot.Defend] = "SHIONTHEBRUISER-SHION_FLOW_GUARD",
            [AbilitySlot.Inhale] = "SHIONTHEBRUISER-SHION_FLOW_CHARGE",
            [AbilitySlot.HypernovaInhale] = "SHIONTHEBRUISER-SHION_BREAK_DOWN",
            [AbilitySlot.AbilityAttack] = "SHIONTHEBRUISER-SHION_DRAGON_SMASH",
            [AbilitySlot.AbilitySkill] = "SHIONTHEBRUISER-SHION_HYPER_GUARD",
            [AbilitySlot.AbilityPower] = "SHIONTHEBRUISER-SHION_DRAGONS_MIGHT",
            [AbilitySlot.OtherAttack] = "SHIONTHEBRUISER-SHION_ENERGY_WAVE",
            [AbilitySlot.OtherSkill] = "SHIONTHEBRUISER-SHION_GUARD",
            [AbilitySlot.OtherPower] = "SHIONTHEBRUISER-SHION_BERSERK_CHARGE",
        },
    };
    public static readonly CopyAbility SillyPaint = new("SILLY_PAINT", Paint, "SHIONTHEBRUISER-SLAL_THE_ENDLESS")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "SHIONTHEBRUISER-SLAL_DICE_SHOTGUN",
            [AbilitySlot.Defend] = "SHIONTHEBRUISER-SLAL_SLIME_IT_OFF",
            [AbilitySlot.Inhale] = "SHIONTHEBRUISER-SLAL_FUNNY_GAG",
            [AbilitySlot.HypernovaInhale] = "SHIONTHEBRUISER-SLAL_ANVIL_GAG",
            [AbilitySlot.AbilityAttack] = "SHIONTHEBRUISER-SLAL_PINBALL_MOVE",
            [AbilitySlot.AbilitySkill] = "SHIONTHEBRUISER-SLAL_REVERSE_BEAM",
            [AbilitySlot.AbilityPower] = "SHIONTHEBRUISER-SLAL_FRIDGE_FORM",
            [AbilitySlot.OtherAttack] = "SHIONTHEBRUISER-SLAL_BACK_SLAP",
            [AbilitySlot.OtherSkill] = "SHIONTHEBRUISER-SLAL_TURN_THE_TABLES",
            [AbilitySlot.OtherPower] = "SHIONTHEBRUISER-SLAL_PIRATE_PARROT_FORM",
        },
    };
    public static readonly CopyAbility BloodNinja = new("BLOOD_NINJA", Ninja, "SHIONTHEBRUISER-SEELS_THE_RECKLESS")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "SHIONTHEBRUISER-SEELS_BLOOD_PUNCH",
            [AbilitySlot.Defend] = "SHIONTHEBRUISER-SEELS_PARRY_ATTEMPT",
            [AbilitySlot.Inhale] = "SHIONTHEBRUISER-SEELS_BYPASS",
            [AbilitySlot.HypernovaInhale] = "SHIONTHEBRUISER-SEELS_FINAL_RUSH",
            [AbilitySlot.AbilityAttack] = "SHIONTHEBRUISER-SEELS_HIGH_REWARD",
            [AbilitySlot.AbilitySkill] = "SHIONTHEBRUISER-SEELS_BLOOD_BATH",
            [AbilitySlot.AbilityPower] = "SHIONTHEBRUISER-SEELS_JOKE_AND_RUN",
            [AbilitySlot.OtherAttack] = "SHIONTHEBRUISER-SEELS_VIOLENT_RUSH",
            [AbilitySlot.OtherSkill] = "SHIONTHEBRUISER-SEELS_WINK",
            [AbilitySlot.OtherPower] = "SHIONTHEBRUISER-SEELS_LAUGH_IT_OFF",
        },
    };
    public static readonly CopyAbility SpireUfo = new("SPIRE_UFO", Ufo, "SHIONTHEBRUISER-FRY_THE_COMMANDER")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "SHIONTHEBRUISER-FRY_SALT_THE_EARTH",
            [AbilitySlot.Defend] = "SHIONTHEBRUISER-FRY_PRAETORIAN_GUARD",
            [AbilitySlot.Inhale] = "SHIONTHEBRUISER-FRY_RUIN_WALK",
            [AbilitySlot.HypernovaInhale] = "SHIONTHEBRUISER-FRY_APOCALYPSE_STROLL",
            [AbilitySlot.AbilityAttack] = "SHIONTHEBRUISER-FRY_INDY_PLOY",
            [AbilitySlot.AbilitySkill] = "SHIONTHEBRUISER-FRY_ATTACK_PATTERN_ALPHA",
            [AbilitySlot.AbilityPower] = "SHIONTHEBRUISER-FRY_IMPROVISED_ARMOUR",
            [AbilitySlot.OtherAttack] = "SHIONTHEBRUISER-FRY_JUST_IN_TIME",
            [AbilitySlot.OtherSkill] = "SHIONTHEBRUISER-FRY_FAKE_TEXTING",
            [AbilitySlot.OtherPower] = "SHIONTHEBRUISER-FRY_BLATANT_LIES",
        },
    };
    public static readonly CopyAbility AzurePlasma = new("AZURE_PLASMA", Plasma, CopenGunvoltId)
    {
        Cards =
        {
            [AbilitySlot.Strike] = "STSGUNVOLTCOPEN-TECHNOS_STRIKE",
            [AbilitySlot.Defend] = "STSGUNVOLTCOPEN-CERBERUS_STRIKE",
            [AbilitySlot.Inhale] = "STSGUNVOLTCOPEN-FLASHFIELD",
            [AbilitySlot.HypernovaInhale] = "STSGUNVOLTCOPEN-LOCK_ON_FLASHFIELD",
            [AbilitySlot.AbilityAttack] = "STSGUNVOLTCOPEN-LUXCALIBUR",
            [AbilitySlot.AbilitySkill] = "STSGUNVOLTCOPEN-IP_ASIMOV_AZURE_STRIKER",
            [AbilitySlot.AbilityPower] = "STSGUNVOLTCOPEN-PREVASION_CHAIN",
            [AbilitySlot.OtherAttack] = "STSGUNVOLTCOPEN-LIGHTNING_ASSAULT",
            [AbilitySlot.OtherSkill] = "STSGUNVOLTCOPEN-SEPTIMAL_SURGE",
            [AbilitySlot.OtherPower] = "STSGUNVOLTCOPEN-BEYOND_THE_BLUE",
        },
        ExtraUpgrades = { [AbilitySlot.HypernovaInhale] = 5 },
    };
    public static readonly CopyAbility CyborgMetal = new("CYBORG_METAL", Metal, CopenGunvoltId)
    {
        Cards =
        {
            [AbilitySlot.Strike] = "STSGUNVOLTCOPEN-RAZOR_STRIKE",
            [AbilitySlot.Defend] = "STSGUNVOLTCOPEN-MISTIC_NOCT",
            [AbilitySlot.Inhale] = "STSGUNVOLTCOPEN-NEON_RAY",
            [AbilitySlot.HypernovaInhale] = "STSGUNVOLTCOPEN-DARKNESS_TRIGGER",
            [AbilitySlot.AbilityAttack] = "STSGUNVOLTCOPEN-PHANTOM_SCYTHE",
            [AbilitySlot.AbilitySkill] = "STSGUNVOLTCOPEN-MUSES_KISS",
            [AbilitySlot.AbilityPower] = "STSGUNVOLTCOPEN-BLASTER_MASTER",
            [AbilitySlot.OtherAttack] = "STSGUNVOLTCOPEN-RISING_CYCLONE",
            [AbilitySlot.OtherSkill] = "STSGUNVOLTCOPEN-VECTOR_SCRAPPER",
            [AbilitySlot.OtherPower] = "STSGUNVOLTCOPEN-IP_COPEN_ADEPT_SLAYER",
        },
    };
    public static readonly CopyAbility DragonSword = new("DRAGON_SWORD", Sword, "EUDENTHEPRINCE-EUDEN_THE_PRINCE")
    {
        Cards =
        {
            [AbilitySlot.Strike] = "EUDENTHEPRINCE-BRAVE_BASTION",
            [AbilitySlot.Defend] = "EUDENTHEPRINCE-BODY_CHECK",
            [AbilitySlot.Inhale] = "EUDENTHEPRINCE-IMPERIAL_CASTLING",
            [AbilitySlot.HypernovaInhale] = "EUDENTHEPRINCE-IMPERIAL_CASTLING",
            [AbilitySlot.AbilityAttack] = "EUDENTHEPRINCE-DRAGONS_CLAW",
            [AbilitySlot.AbilitySkill] = "EUDENTHEPRINCE-DARK_DEMENTIA",
            [AbilitySlot.AbilityPower] = "EUDENTHEPRINCE-VICTORIA_STRATEGY",
            [AbilitySlot.OtherAttack] = "EUDENTHEPRINCE-PARRYING_SLASH",
            [AbilitySlot.OtherSkill] = "EUDENTHEPRINCE-TIMES_RESPITE",
            [AbilitySlot.OtherPower] = "EUDENTHEPRINCE-LETHAL_STRATAGEM",
        },
    };

    private static readonly Dictionary<string, CopyAbility> ById = new CopyAbility[]
    {
        Animal, Beam, Bomb, Cook, Copy, Crash, Cupid, Cutter, Fighter, Fire, Ghost, Hammer, Jet, Metal, Mike,
        Mirror, Needle, Ninja, Paint, Parasol, Plasma, Sleep, Stone, Suplex, Sword, Ufo, Wheel, Wing, YoYo,
        DemonSword, PoisonNinja, StarryUfo, ErrorBeam, BoneSuplex, FoolishCupid, DragonFighter, SillyPaint,
        BloodNinja, SpireUfo, AzurePlasma, CyborgMetal, DragonSword,
    }.ToDictionary(a => a.Id);

    /// <summary>Every named ability (not the automatic ones).</summary>
    public static IEnumerable<CopyAbility> All => ById.Values;

    /// <summary>The ones Kirby can get in this game: not those of characters whose mod isn't there.</summary>
    public static IEnumerable<CopyAbility> Obtainable => All.Where(a => a.CharacterId == null || a.Character != null);

    /// <summary>Copen and Gunvolt have two: see <see cref="From(Player)"/>.</summary>
    private static readonly Dictionary<string, CopyAbility> ByCharacter = ById.Values
        .Where(a => a.CharacterId is not (null or CopenGunvoltId)).ToDictionary(a => a.CharacterId!);

    /// <summary>The ability saved under that ID. Null when there's none (or its character's mod is gone).</summary>
    public static CopyAbility? Get(string? id)
    {
        if (string.IsNullOrEmpty(id)) return null;
        return ById.TryGetValue(id, out var ability) ? ability : AutomaticAbility.Get(id);
    }

    /// <summary>
    /// The ability Kirby really gets: for <see cref="Random"/>, any that isn't a character's, nor the one he has. Uses the
    /// run's shared random numbers, so only when gaining it.
    /// </summary>
    public static CopyAbility Roll(CopyAbility ability, Player player)
    {
        if (ability != Random) return ability;
        return RandomChoices(player, 1)[0];
    }

    /// <summary>Different abilities, none of them a character's or the one he has. Uses the run's shared random numbers.</summary>
    public static IReadOnlyList<CopyAbility> RandomChoices(Player player, int count)
    {
        var options = All.Where(a => a.CharacterId == null && a.Id != CopyAbilityState.AbilityId[player]).ToList();
        var choices = new List<CopyAbility>();
        while (choices.Count < count && player.RunState.Rng.CombatCardGeneration.NextItem(options) is { } choice)
        {
            options.Remove(choice);
            choices.Add(choice);
        }
        return choices;
    }

    /// <summary>The ability Kirby gets from that creature (<see cref="Random"/> for a random one), or null.</summary>
    public static CopyAbility? From(Creature creature)
    {
        if (creature.Player is { } player) return creature == player.Creature ? From(player) : null;
        if (creature.Monster is not { } monster) return null;
        if (EnemyAbilities.ByMonster.TryGetValue(monster.Id.Entry, out var ability)) return ability;
        return creature.Side == CombatSide.Enemy ? Random : null;
    }

    private static CopyAbility? From(Player player)
    {
        if (player.IsKirby()) return null;
        var id = player.Character.Id.Entry;
        if (id == CopenGunvoltId) return GunvoltInterop.IsGunvoltTaggedIn(player) ? AzurePlasma : CyborgMetal;
        return ByCharacter.TryGetValue(id, out var ability) ? ability : AutomaticAbility.For(player.Character);
    }
}
