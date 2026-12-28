using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Models.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>
/// What comes with some abilities. The gauges and powers stay for as long as Kirby has the ability; what he gets once, when he
/// gains it, stays after that. Nothing happens for the ones from mods that aren't there.
/// <list type="bullet">
/// <item>Azure Plasma: 100 EP, as Septimal Gift's (<see cref="IsLostWith"/>).</item>
/// <item>Cyborg Metal: Kudos, up to 300 (<see cref="KudosGauge"/>).</item>
/// <item>Dragon Sword: a Shapeshift Gauge of 50% (<see cref="DragonGaugePatches"/>) and Midgardsormr. Also Midgardsormr
/// Zero with a Hypernova Inhale.</item>
/// <item>Silly Paint: the cards he has when he gets it gain Novel.</item>
/// <item>Spire U.F.O.: 3 Stars when he gets it, and more each turn (<see cref="CopyAbilityPower"/>).</item>
/// <item>Starry U.F.O.: The Sealed Throne's power.</item>
/// <item>Error Beam, once: 3 Orb Slots and a Lightning Orb.</item>
/// <item>Bone Suplex, once: Summon 6.</item>
/// <item>Foolish Cupid, once: an Arrow.</item>
/// </list>
/// </summary>
public static class AbilityGauges
{
    private const int FullEp = 100;
    private const int SpireUfoStars = 3;
    private const int ErrorBeamSlots = 3;
    private const int BoneSuplexSummon = 6;

    /// <summary>What they give isn't taken back.</summary>
    private static readonly CopyAbility[] GivenOnce =
    [
        CopyAbilities.SillyPaint, CopyAbilities.SpireUfo, CopyAbilities.ErrorBeam, CopyAbilities.BoneSuplex,
        CopyAbilities.FoolishCupid,
    ];

    private static readonly CopyAbility[] GivenWhileHeld =
        [CopyAbilities.AzurePlasma, CopyAbilities.CyborgMetal, CopyAbilities.DragonSword, CopyAbilities.StarryUfo];

    private static readonly SpireField<PlayerCombatState, HashSet<CopyAbility>> Given = new(() => []);

    /// <summary>The Dragons he only has thanks to the ability.</summary>
    private static readonly SpireField<PlayerCombatState, List<CardModel>> Dragons = new(() => []);

    /// <summary>Also the previous one, with Power Combo.</summary>
    public static bool Has(Player player, CopyAbility ability) =>
        CopyAbilityState.Ability(player) == ability || player.Creature.GetPower<PowerComboPower>()?.OtherAbility == ability;

    /// <summary>Gives the gauges of the abilities he just got, and takes the ones of those he doesn't have any more.</summary>
    public static async Task Update(Player player)
    {
        if (player.PlayerCombatState is not { } combat) return;
        var given = Given[combat]!;
        foreach (var ability in GivenWhileHeld.Concat(GivenOnce))
        {
            var isOnlyGivenOnce = GivenOnce.Contains(ability);
            // Getting off Wheelie Rider isn't getting the ability again
            if (isOnlyGivenOnce && CopyAbilityState.IsRiding(player)) continue;
            var has = Has(player, ability);
            if (has == given.Contains(ability)) continue;
            if (has) given.Add(ability);
            else given.Remove(ability);

            if (isOnlyGivenOnce)
            {
                if (has) await GiveOnce(player, combat, ability);
            }
            else if (ability == CopyAbilities.AzurePlasma) await (has ? FillEp(player) : RemovePower(player, "STSGUNVOLTCOPEN-SEPTIMAL_GIFT_POWER"));
            else if (ability == CopyAbilities.StarryUfo) await ChangeSealedThrone(player, has ? 1 : -1);
            else if (ability == CopyAbilities.DragonSword) await (has ? AddDragons(player, combat) : RemoveDragons(player, combat));
            else if (has) KudosGauge.Open(player);
            else KudosGauge.Close(player);
        }
    }

    private static async Task GiveOnce(Player player, PlayerCombatState combat, CopyAbility ability)
    {
        if (ability == CopyAbilities.SillyPaint) await MakeCardsNovel(player, combat);
        else if (ability == CopyAbilities.SpireUfo) await PlayerCmd.GainStars(SpireUfoStars, player);
        else if (ability == CopyAbilities.ErrorBeam)
        {
            await OrbCmd.AddSlots(player, ErrorBeamSlots);
            await OrbCmd.Channel<LightningOrb>(new BlockingPlayerChoiceContext(), player);
        }
        else if (ability == CopyAbilities.BoneSuplex) await OstyCmd.Summon(new BlockingPlayerChoiceContext(), player, BoneSuplexSummon, null);
        else if (ability == CopyAbilities.FoolishCupid) ArrowCmd.GainArrowSlot(player);
    }

    /// <summary>Only the ability's share: he can also have played the card.</summary>
    private static async Task ChangeSealedThrone(Player player, int amount)
    {
        var kirby = player.Creature;
        if (amount > 0) await PowerCmd.Apply<TheSealedThronePower>(new ThrowingPlayerChoiceContext(), kirby, amount, kirby, null);
        else if (kirby.GetPower<TheSealedThronePower>() is { } throne)
            await PowerCmd.ModifyAmount(new ThrowingPlayerChoiceContext(), throne, amount, kirby, null);
    }

    public static void OpenKudos(Player player)
    {
        if (Has(player, CopyAbilities.CyborgMetal)) KudosGauge.Open(player);
    }

    public static bool IsLostWith(Player player, PowerModel power) =>
        power.Id.Entry == "STSGUNVOLTCOPEN-OVERHEAT_POWER" && Has(player, CopyAbilities.AzurePlasma);

    private static async Task MakeCardsNovel(Player player, PlayerCombatState combat)
    {
        if (CopyAbility.FindCard("SHIONTHEBRUISER-SLAL_FUNNY_GAG") == null) return;
        await ShionInterop.EnsureCreatureHasNovelTracker(player.Creature);
        foreach (var card in combat.AllCards.ToList()) ShionInterop.AddNovel(card);
    }

    private static async Task FillEp(Player player)
    {
        if (ModelDb.GetByIdOrNull<PowerModel>(new ModelId("POWER", "STSGUNVOLTCOPEN-SEPTIMAL_GIFT_POWER")) is not { } gift) return;
        var missing = FullEp - (player.Creature.Powers.FirstOrDefault(p => p.Id == gift.Id)?.Amount ?? 0);
        if (missing > 0)
            await PowerCmd.Apply(new ThrowingPlayerChoiceContext(), gift.ToMutable(), player.Creature, missing, null, null);
    }

    private static async Task RemovePower(Player player, string id) =>
        await PowerCmd.Remove(player.Creature.Powers.FirstOrDefault(p => p.Id.Entry == id));

    private static Task AddDragons(Player player, PlayerCombatState combat)
    {
        AddDragon(player, combat, "EUDENTHEPRINCE-MIDGARDSORMR");
        if (AbilityCards.HasChanged(player, AbilitySlot.HypernovaInhale)) AddDragon(player, combat, "EUDENTHEPRINCE-MIDGARDSORMR_ZERO");
        return Task.CompletedTask;
    }

    private static void AddDragon(Player player, PlayerCombatState combat, string id)
    {
        if (CopyAbility.FindCard(id) is not { } canonical || EudenInterop.DragonPile(player) is not { } pile) return;
        var dragon = player.Creature.CombatState!.CreateCard(canonical, player);
        Dragons[combat]!.Add(dragon);
        // Not silent: that's what numbers the card in multiplayer
        pile.AddInternal(dragon);
    }

    /// <summary>He also stops being one, unless it could be a Dragon of his own.</summary>
    private static async Task RemoveDragons(Player player, PlayerCombatState combat)
    {
        if (!DragonGaugePatches.HasOwnDragon(player)) await RemovePower(player, "EUDENTHEPRINCE-SHAPESHIFTED_POWER");
        var dragons = Dragons[combat]!.Where(c => c.Pile is { IsCombatPile: true }).ToList();
        Dragons[combat]!.Clear();
        await CardPileCmd.RemoveFromCombat(dragons, skipVisuals: true);
    }
}
