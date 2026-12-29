using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Trinkets;

internal sealed class PowderDispensing : OptionalDispenseItemBehavior
{
    public override ItemInstance Execute(BlockSource blockSource, ItemInstance itemInstance,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        Level level = blockSource.GetWorld();
        BlockPos front = blockSource.GetPos()
            .Relative(blockSource.GetBlockState().GetValue(DispenserBlock.Facing));
        outcome = DefaultDispenseItemBehaviorOutcome.Failure;
        foreach (Entity entity in level.GetEntitiesOfClass(typeof(LivingEntity), AABB.NewPermanent(front)))
        {
            if (itemInstance.IsEmpty())
                break;
            if (Transformations.TryTransform((LivingEntity)entity, itemInstance, false))
                outcome = DefaultDispenseItemBehaviorOutcome.Success;
        }

        return itemInstance;
    }
}
