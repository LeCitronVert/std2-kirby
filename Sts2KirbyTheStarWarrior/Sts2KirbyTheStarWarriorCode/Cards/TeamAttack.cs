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

/// <summary>Multiplayer. Adds 8X (10X) Spitting damage to an attack on ALL enemies at the end of the turn (<see cref="TeamAttackPower"/>). Made by Piggyback.</summary>
public class TeamAttack() : Sts2KirbyTheStarWarriorCard(0, CardType.Attack, CardRarity.Token, TargetType.Self)
{
    public override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
    protected override bool HasEnergyCostX => true;
    protected override HashSet<CardTag> CanonicalTags => [KirbyCardTags.Spitting];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Added", 8M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Spitting];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var damage = DynamicVars["Added"].BaseValue * ResolveEnergyXValue();
        await PowerCmd.Apply<TeamAttackPower>(choiceContext, Owner.Creature, damage, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Added"].UpgradeValueBy(2M);
}
