using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Deal 9 (12) damage to ALL enemies 2 times. Apply 2 (3) Vulnerable to those whose Block it breaks.</summary>
public class FinalCutter() : Sts2KirbyTheStarWarriorCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(9M, ValueProp.Move), new PowerVar<VulnerablePower>(2M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(2).FromCard(this, play)
            .TargetingAllOpponents(combatState).WithHitFx("vfx/vfx_giant_horizontal_slash").Execute(choiceContext);
        var broken = attack.Results.SelectMany(hit => hit).Where(r => r.WasBlockBroken && r.Receiver.IsAlive)
            .Select(r => r.Receiver).Distinct().ToList();
        await PowerCmd.Apply<VulnerablePower>(choiceContext, broken, DynamicVars.Vulnerable.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3M);
        DynamicVars.Vulnerable.UpgradeValueBy(1M);
    }
}
