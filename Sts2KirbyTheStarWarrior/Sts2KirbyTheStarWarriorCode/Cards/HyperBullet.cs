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

/// <summary>Ability. Frees the enemies, shooting them one after the other: 10 (12) Spitting damage to each, and to the enemy it lands on, the frontmost other one (itself again when it's alone).</summary>
public class HyperBullet() : InhaledEnemyCard(CardType.Attack)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability, ..base.CanonicalKeywords];
    protected override HashSet<CardTag> CanonicalTags => [KirbyCardTags.Spitting];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10M, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Spitting];
    protected override (string Trigger, float Delay) Animation => ("Spit", 0.2f);

    protected override async Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play)
    {
        foreach (var enemy in InhaledEnemies)
        {
            if (!enemy.IsHittable) continue;
            await Hit(choiceContext, play, enemy);
            var enemies = Owner.Creature.CombatState?.HittableEnemies ?? [];
            if ((enemies.FirstOrDefault(e => e != enemy) ?? enemies.FirstOrDefault()) is { } landedOn)
                await Hit(choiceContext, play, landedOn);
        }
    }

    private async Task Hit(PlayerChoiceContext choiceContext, CardPlay play, Creature target) =>
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(target)
            .WithAttackerAnim("Spit", 0.1f).WithHitFx("vfx/vfx_attack_blunt").Execute(choiceContext);

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2M);
}
