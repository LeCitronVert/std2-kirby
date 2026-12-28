using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Cards;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

/// <summary>An Air Bullet(+) with a random enchantment for each Attack played, Air Bullets aside. One power per card played.</summary>
public class MegaAirBulletPower : Sts2KirbyTheStarWarriorPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Upgraded", 0M)];

    public void Upgrade()
    {
        AssertMutable();
        DynamicVars["Upgraded"].BaseValue = 1M;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (Owner.Player is not { } player || cardPlay.Card.Owner != player) return;
        if (cardPlay.Card.Type != CardType.Attack || cardPlay.Card is AirBullet) return;
        Flash();
        await AirBulletCmd.AddToHand(player, 1, DynamicVars["Upgraded"].BaseValue > 0M, isEnchanted: true);
    }
}
