using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Frees the enemies, dealing 20 (24) Spitting damage to ALL enemies.</summary>
public class BlasterBullet() : InhaledEnemyCard(CardType.Attack)
{
    protected override HashSet<CardTag> CanonicalTags => [KirbyCardTags.Spitting];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(20M, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Spitting];
    protected override (string Trigger, float Delay) Animation => ("Spit", 0.2f);

    protected override async Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (Owner.Creature.CombatState is not { } combatState) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).TargetingAllOpponents(combatState)
            .WithNoAttackerAnim().WithHitFx("vfx/vfx_attack_blunt").SpawningHitVfxOnEachCreature().Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4M);
}
