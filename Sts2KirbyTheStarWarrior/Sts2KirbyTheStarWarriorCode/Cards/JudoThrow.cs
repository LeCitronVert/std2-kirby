using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Fighter's: deal 1 damage. The enemy loses as much Strength as the unblocked damage, this turn (for 2 turns). Mighty.</summary>
public class JudoThrow() : Sts2KirbyTheStarWarriorCard(2, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Mighty];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(1M, ValueProp.Move), new DynamicVar("Turns", 1M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<VigorPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3").Execute(choiceContext);
        var unblocked = attack.Results.SelectMany(hit => hit).Sum(result => result.UnblockedDamage);
        await JudoThrowPower.Apply(choiceContext, play.Target, unblocked, DynamicVars["Turns"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["Turns"].UpgradeValueBy(1M);
}
