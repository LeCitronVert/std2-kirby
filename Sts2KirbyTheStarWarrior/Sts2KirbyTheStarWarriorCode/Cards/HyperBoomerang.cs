using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Cutter's: deal 11 (14) damage to ALL enemies twice. Boomerang 4.</summary>
public class HyperBoomerang() : Sts2KirbyTheStarWarriorCard(2, CardType.Attack, CardRarity.Token, TargetType.AllEnemies)
{
    protected override HashSet<CardTag> CanonicalTags => [KirbyCardTags.Boomerang];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [KirbyHoverTips.Boomerang, HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(11M, ValueProp.Move), new HitCountVar(2), new BoomerangVar(4M)];

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);
        BoomerangCmd.AddToDescription(this, description);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars[HitCountVar.defaultName].IntValue)
            .FromCard(this, play).TargetingAllOpponents(combatState)
            .BeforeDamage(() => CutterBlade.Throw(Owner.Creature, Enemies))
            .WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
        await BoomerangCmd.Apply(choiceContext, this, Enemies);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3M);
}
