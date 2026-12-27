using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Ability. The next (2) Spitting attack(s) deal 3 more damage.</summary>
public class AirDrop() : Sts2KirbyTheStarWarriorCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Attacks", 1M), new DynamicVar("Bonus", AirDropPower.Bonus)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Spitting];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<AirDropPower>(choiceContext, Owner.Creature, DynamicVars["Attacks"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Attacks"].UpgradeValueBy(1M);
}
