using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Powers;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Abilities;

/// <summary>A card's Boomerang amount, shown with what Cleaving Cutter adds.</summary>
public class BoomerangVar(decimal amount) : DynamicVar(Key, amount)
{
    public const string Key = "Boomerang";

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        if (runGlobalHooks && card.CombatState != null)
            PreviewValue = BaseValue + card.Owner.Creature.GetPowerAmount<CleavingCutterPower>();
    }
}
