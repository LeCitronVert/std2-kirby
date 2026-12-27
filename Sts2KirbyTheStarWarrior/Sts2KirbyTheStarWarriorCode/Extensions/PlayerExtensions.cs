using MegaCrit.Sts2.Core.Entities.Players;

namespace Sts2KirbyTheStarWarrior.Sts2KirbyTheStarWarriorCode.Extensions;

public static class PlayerExtensions
{
    public static bool IsKirby(this Player player) => player.Character is Character.Sts2KirbyTheStarWarrior;
}
