using BaseLib.Patches.Saves;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Potions;

/// <summary>Gives a player Block: as much as the <see cref="Cards.CookAndTakeout"/> that made it healed. Only that card makes it.</summary>
public class Leftovers : Sts2KirbyTheStarWarriorPotion
{
    /// <summary>The game never rolls this rarity.</summary>
    public override PotionRarity Rarity => PotionRarity.Token;
    public override bool CanBeGeneratedInCombat => false;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyPlayer;
    public override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Block)];

    /// <summary>The text shows an X where there's no amount: in the potion lab and on the card.</summary>
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(0M, ValueProp.Unpowered), new StringVar("Amount", "X")];

    public override string CustomPackedImagePath => "potions/leftovers.png".ImagePath();
    public override string CustomLargeImagePath => "potions/big/leftovers.png".ImagePath();
    public override string CustomPackedOutlinePath => "potions/leftovers_outline.png".ImagePath();

    public int Block
    {
        get => DynamicVars.Block.IntValue;
        set
        {
            DynamicVars.Block.BaseValue = value;
            ((StringVar)DynamicVars["Amount"]).StringValue = $"{value}";
        }
    }

    /// <summary>The game only saves which potion it is. Called once, when the mod loads.</summary>
    public static void SaveBlock() => ExtendedSaveTypes.RegisterSavedValue<PotionModel, int>("KirbyLeftoversBlock",
        potion => potion is Leftovers leftovers ? leftovers.Block : 0,
        (potion, block) =>
        {
            if (potion is Leftovers leftovers) leftovers.Block = block;
        },
        (block, writer) => writer.WriteInt(block), reader => reader.ReadInt());

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        AssertValidForTargetedPotion(target);
        await CreatureCmd.GainBlock(target, DynamicVars.Block, null);
    }
}
