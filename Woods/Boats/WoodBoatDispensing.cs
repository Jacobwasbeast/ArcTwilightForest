using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Woods.Boats;

internal sealed class WoodBoatDispensing : DefaultDispenseItemBehavior
{
    private const double Reach = 1.125;

    public override ItemInstance Execute(BlockSource source, ItemInstance item,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        Level level = source.GetWorld();
        Direction facing = source.GetBlockState().GetValue(DispenserBlock.Facing);
        BlockPos ahead = source.GetPos().Relative(facing);
        Material material = level.GetBlockState(ahead).GetMaterial();
        bool isWater = material == Material.Water;
        bool isAbove = material == Material.Air && level.GetBlockState(ahead.Below()).GetMaterial() == Material.Water;
        if (!isWater && !isAbove || WoodBoats.HasTooMany(level))
            return base.Execute(source, item, ref outcome);
        outcome = DefaultDispenseItemBehaviorOutcome.Success;
        level.AddEntity(((WoodBoatItem)item.GetItem()).Launch(level, source.GetX() + facing.StepX * Reach,
            source.GetY() + facing.StepY * Reach + (isWater ? 1.0 : 0.0), source.GetZ() + facing.StepZ * Reach,
            facing.GetOpposite().ToYRot()));
        item.Shrink(1);
        return item;
    }
}
