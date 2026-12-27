using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>
/// Free the inhaled enemy, dealing 3 (4) damage to it and 6 (8) to the frontmost enemy: the first other one, or the freed
/// one again when it's alone.
/// </summary>
public class StarBullet() : InhaledEnemyCard(CardType.Attack)
{
    private const string FrontDamage = "FrontDamage";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3M, ValueProp.Move), new DamageVar(FrontDamage, 6M, ValueProp.Move)];

    protected override async Task AfterFreed(PlayerChoiceContext choiceContext, CardPlay play, Creature enemy)
    {
        if (enemy.IsHittable) await Hit(choiceContext, play, enemy, DynamicVars.Damage.BaseValue);

        var enemies = Owner.Creature.CombatState?.HittableEnemies ?? [];
        if ((enemies.FirstOrDefault(e => e != enemy) ?? enemies.FirstOrDefault()) is { } front)
            await Hit(choiceContext, play, front, DynamicVars[FrontDamage].BaseValue);
    }

    private async Task Hit(PlayerChoiceContext choiceContext, CardPlay play, Creature target, decimal damage) =>
        await DamageCmd.Attack(damage).FromCard(this, play).Targeting(target)
            .WithHitFx("vfx/vfx_attack_blunt").Execute(choiceContext);

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1M);
        DynamicVars[FrontDamage].UpgradeValueBy(2M);
    }
}
