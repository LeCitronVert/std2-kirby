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

/// <summary>Bomb's: Bomb 3: deal 6 (8) damage 3 times, and apply 3 Bombs.</summary>
public class BombBowl() : AbilityReplacementCard(0, CardType.Attack, TargetType.AnyEnemy)
{
    private const int BombsUsed = 3;

    protected override bool IsPlayable => CombatState == null || BombCmd.Count(Owner.Creature) >= BombsUsed;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(6M, ValueProp.Move), new HitCountVar(3), new PowerVar<BombPower>(3M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Bomb, HoverTipFactory.FromPower<BurntPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        if (!await BombCmd.TryUse(choiceContext, Owner.Creature, BombsUsed)) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars[HitCountVar.defaultName].IntValue)
            .FromCard(this, play).Targeting(play.Target).BeforeDamage(() => BombEffects.Roll(Owner.Creature, play.Target))
            .WithHitFx(null, null, "blunt_attack.mp3").Execute(choiceContext);
        await BombCmd.Give(choiceContext, play.Target, DynamicVars["BombPower"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2M);
}
