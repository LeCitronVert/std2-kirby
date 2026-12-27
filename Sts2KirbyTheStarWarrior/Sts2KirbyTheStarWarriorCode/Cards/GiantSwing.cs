using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Ability. Apply 2 (3) Flattened and 2 (3) Weak to ALL enemies who intend to attack. Add an Ultra Giant Swing(+) to the hand.</summary>
public class GiantSwing() : Sts2KirbyTheStarWarriorCard(2, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Flattened", 2M), new PowerVar<WeakPower>(2M)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<FlattenedPower>(), HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromCard<UltraGiantSwing>(IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        var attackers = Enemies.Where(IntendsToAttack).ToList();
        await PowerCmd.Apply<FlattenedPower>(choiceContext, attackers, DynamicVars["Flattened"].BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(choiceContext, attackers, DynamicVars.Weak.BaseValue, Owner.Creature, this);
        if (CombatState?.CreateCard<UltraGiantSwing>(Owner) is not { } swing) return;
        if (IsUpgraded) CardCmd.Upgrade(swing, CardPreviewStyle.None);
        await CardPileCmd.AddGeneratedCardToCombat(swing, PileType.Hand, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Flattened"].UpgradeValueBy(1M);
        DynamicVars.Weak.UpgradeValueBy(1M);
    }
}
