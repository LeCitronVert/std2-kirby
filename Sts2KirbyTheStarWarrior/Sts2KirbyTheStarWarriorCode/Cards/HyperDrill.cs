using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Animal's: deal 4 damage 4 (5) times.</summary>
public class HyperDrill() : Sts2KirbyTheStarWarriorCard(2, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4M, ValueProp.Move), new HitCountVar(4)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        var hit = 0;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(DynamicVars[HitCountVar.defaultName].IntValue)
            .FromCard(this, play).Targeting(play.Target)
            .BeforeDamage(() => AnimalClaws.Scratch(play.Target, hit++))
            .WithHitFx(null, null, "slash_attack.mp3").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars[HitCountVar.defaultName].UpgradeValueBy(1M);
}
