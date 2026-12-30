using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Bomb's: deal 1 damage and apply 1 Bomb to ALL enemies X (X+1) times.</summary>
public class ChainBomb() : AbilityReplacementCard(0, CardType.Attack, TargetType.AllEnemies)
{
    protected override bool HasEnergyCostX => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(1M, ValueProp.Move)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Bomb, HoverTipFactory.FromPower<BurntPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CombatState is not { } combatState) return;
        var times = ResolveEnergyXValue() + (IsUpgraded ? 1 : 0);
        if (times == 0) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(times).FromCard(this, play)
            .TargetingAllOpponents(combatState).BeforeDamage(() => BombEffects.Throw(Owner.Creature, Enemies))
            .WithHitFx(null, null, "blunt_attack.mp3").Execute(choiceContext);
        // In one bundle, as they'd all explode at the same time
        foreach (var enemy in Enemies.ToList()) await BombCmd.Give(choiceContext, enemy, times, this);
    }
}
