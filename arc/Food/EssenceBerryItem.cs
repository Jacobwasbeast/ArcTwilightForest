using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Food;

public sealed class EssenceBerryItem : Item
{
    private const int LeastExperience = 6;
    private const int ExtraExperience = 14;

    internal EssenceBerryItem()
    {
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance stack = player.GetItemInHand(hand);
        if (!level.IsClientSide)
        {
            level.AddEntity(new ExperienceOrb(level, player.X, player.Y + 1.0, player.Z,
                LeastExperience + level.Random.NextInt(ExtraExperience)));
        }

        if (!player.Abilities.Instabuild)
            stack.Shrink(1);
        return new InteractionResultHolder(InteractionResult.Success, stack);
    }
}
