using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Visuals;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

/// <summary>Bomb's: use ALL the Bombs, and apply that many to Kirby and ALL enemies (only the enemies). Never to allies.</summary>
public class BombsAway() : AbilityReplacementCard(0, CardType.Skill, TargetType.AllEnemies)
{
    protected override bool IsPlayable => CombatState == null || BombCmd.Count(Owner.Creature) > 0;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [KirbyHoverTips.Bomb, HoverTipFactory.FromPower<BurntPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var bombs = BombCmd.Count(Owner.Creature);
        if (bombs == 0 || !await BombCmd.TryUse(choiceContext, Owner.Creature, bombs)) return;
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await BombEffects.Throw(Owner.Creature, Enemies, explodes: false);
        foreach (var enemy in Enemies.ToList()) await BombCmd.Give(choiceContext, enemy, bombs, this);
        if (!IsUpgraded) await BombCmd.Give(choiceContext, Owner.Creature, bombs, this);
    }
}
