using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Swap the Copy Ability and its Ouch! with the banked one (saved with the run). Either can be missing. Costs 1 less upgraded.</summary>
public class BubbleStash() : Sts2KirbyTheStarWarriorCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.CopyAbility, HoverTipFactory.FromPower<OuchPower>()];
    protected override bool IsPlayable => CombatState == null || CopyAbilityCmd.CanSwapBanked(Owner);

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        var owner = IsMutable ? Owner : null;
        var banked = owner == null ? null : CopyAbilityState.Banked(owner);
        description.Add("HasBanked", banked != null);
        description.Add("Banked", banked?.Name ?? "");
        description.Add("BankedOuch", banked == null ? 0 : CopyAbilityState.BankedOuch[owner!]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CopyAbilityCmd.SwapBanked(choiceContext, Owner);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
