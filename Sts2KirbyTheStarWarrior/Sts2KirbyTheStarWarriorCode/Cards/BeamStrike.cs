using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Beam's: deal 9 (10) damage. Apply 3 (4) Burnt.</summary>
public class BeamStrike() : AbilityReplacementCard(1, CardType.Attack, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9M, ValueProp.Move), new PowerVar<BurntPower>(3M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<BurntPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target)
            .WithHitFx(null, null, "blunt_attack.mp3")
            .ExecuteBeam(choiceContext, target => BeamEffects.Whip(Owner.Creature, target));
        // Not only the card's target: Ultra Charge makes it hit all of them
        foreach (var enemy in attack.Results.SelectMany(hit => hit).Select(result => result.Receiver).Distinct().Where(c => c.IsHittable).ToList())
            await PowerCmd.Apply<BurntPower>(choiceContext, enemy, DynamicVars["BurntPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1M);
        DynamicVars["BurntPower"].UpgradeValueBy(1M);
    }
}
