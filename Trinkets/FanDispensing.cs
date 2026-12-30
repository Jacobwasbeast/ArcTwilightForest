using ArcTwilightForest.Gear;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Trinkets;

internal sealed class FanDispensing : OptionalDispenseItemBehavior
{
    private const double Reach = 3.0;

    public override ItemInstance Execute(BlockSource blockSource, ItemInstance itemInstance,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        Level level = blockSource.GetWorld();
        Direction facing = blockSource.GetBlockState().GetValue(DispenserBlock.Facing);
        BlockPos front = blockSource.GetPos().Relative(facing);
        var box = new AABB(front.X - Reach, front.Y - Reach, front.Z - Reach, front.X + 1 + Reach,
            front.Y + 1 + Reach, front.Z + 1 + Reach);
        var pushed = level.GetEntitiesOfClass(typeof(LivingEntity), box);
        if (pushed.Count >= Wear.GetLeft(itemInstance))
        {
            outcome = DefaultDispenseItemBehaviorOutcome.Failure;
            return itemInstance;
        }

        foreach (Entity entity in pushed)
        {
            if (!entity.IsPushable(null))
                continue;
            entity.Xd = facing.StepX;
            entity.Yd = facing.StepY;
            entity.Zd = facing.StepZ;
            entity.HurtMarked = true;
            Wear.Spend(itemInstance, 1, null);
        }

        return itemInstance;
    }

    public override void PlaySound(BlockSource source, DefaultDispenseItemBehaviorOutcome outcome)
    {
        Level level = source.GetWorld();
        if (outcome == DefaultDispenseItemBehaviorOutcome.Failure)
            base.PlaySound(source, outcome);
        else
            level.PlaySound(null, source.GetPos(), TwilightSounds.FanWhoosh, SoundSource.Blocks,
                1.0f + level.Random.NextFloat(),
                level.Random.NextFloat() * PeacockFanItem.PitchRange + PeacockFanItem.LowestPitch,
                TwilightSounds.Range);
    }
}
