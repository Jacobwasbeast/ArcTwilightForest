using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Candles;

internal sealed class CandleDispensing : OptionalDispenseItemBehavior
{
    public override ItemInstance Execute(BlockSource blockSource, ItemInstance itemInstance,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        BlockPos front = blockSource.GetPos()
            .Relative(blockSource.GetBlockState().GetValue(DispenserBlock.Facing));
        if (TryPlace(blockSource.GetWorld(), front, CandleColour.Of(itemInstance)))
            itemInstance.Shrink(1);
        else
            outcome = DefaultDispenseItemBehaviorOutcome.Failure;
        return itemInstance;
    }

    private static bool TryPlace(Level level, BlockPos pos, CandleColour colour)
    {
        switch (level.GetBlockEntity(pos))
        {
            case SkullCandleEntity skull:
                return SkullCandleBlock.TryStack(level, pos, skull, colour);
            case CandelabraEntity candelabra:
                return CandelabraBlock.TryFill(level, pos, candelabra, colour);
        }

        if (!SkullCandles.IsBareSkull(level, pos))
            return false;
        SkullCandles.Top(level, pos, colour);
        return true;
    }
}
