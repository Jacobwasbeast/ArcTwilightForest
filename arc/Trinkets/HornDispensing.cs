using ArcTwilightForest.Gear;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Trinkets;

internal sealed class HornDispensing : OptionalDispenseItemBehavior
{
    public override ItemInstance Execute(BlockSource blockSource, ItemInstance itemInstance,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        Level level = blockSource.GetWorld();
        BlockPos front = blockSource.GetPos()
            .Relative(blockSource.GetBlockState().GetValue(DispenserBlock.Facing));
        if (Wear.GetLeft(itemInstance) <= 1 || !Crumbling.CanCrumble(level.GetBlock(front)))
        {
            outcome = DefaultDispenseItemBehaviorOutcome.Failure;
            return itemInstance;
        }

        Crumbling.Crumble(level, front);
        Wear.Spend(itemInstance, 1, null);
        return itemInstance;
    }
}
