using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Relics;

/// <summary>Kirby's starter relics: every 3 times he deals unblocked damage, removes some Ouch!. The count is saved.</summary>
public abstract class OuchRemovingRelic : Sts2KirbyTheStarWarriorRelic
{
    private int _kirbyHitsDealt;

    /// <summary>How many Ouch! are removed.</summary>
    protected abstract int OuchRemoved { get; }

    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool ShowCounter => true;
    public override int DisplayAmount => KirbyHitsDealt;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Hits", 3M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<OuchPower>()];

    [SavedProperty]
    public int KirbyHitsDealt
    {
        get => _kirbyHitsDealt;
        set
        {
            AssertMutable();
            _kirbyHitsDealt = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner.Creature || target == dealer || result.UnblockedDamage <= 0) return;
        if (KirbyHitsDealt + 1 < DynamicVars["Hits"].IntValue)
        {
            KirbyHitsDealt++;
            return;
        }
        KirbyHitsDealt = 0;
        if (!Owner.Creature.HasPower<OuchPower>()) return;
        Flash();
        await CopyAbilityCmd.RemoveOuch(choiceContext, Owner, OuchRemoved);
    }
}
