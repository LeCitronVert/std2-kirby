using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Enums;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Ability. Innate. Inhale the frontmost enemy, adding Swallow(+) and Star Bullet(+) to the hand.</summary>
public class Inhale() : Sts2KirbyTheStarWarriorCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [KirbyKeywords.Ability, CardKeyword.Innate];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        KirbyHoverTips.CopyAbility,
        HoverTipFactory.FromCard<Swallow>(IsUpgraded),
        HoverTipFactory.FromCard<StarBullet>(IsUpgraded),
    ];

    private Creature? FrontmostEnemy => CombatState?.HittableEnemies.FirstOrDefault();

    protected override bool IsPlayable => CombatState == null || FrontmostEnemy != null;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (FrontmostEnemy is not { } enemy) return;
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<InhaledPower>(choiceContext, enemy, 1, Owner.Creature, this);
        if (!enemy.HasPower<InhaledPower>()) return;

        InhaledEnemyCard[] cards =
            [CombatState!.CreateCard<Swallow>(Owner), CombatState.CreateCard<StarBullet>(Owner)];
        foreach (var card in cards)
        {
            card.InhaledEnemy = enemy;
            if (IsUpgraded) CardCmd.Upgrade(card, CardPreviewStyle.None);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }
}
