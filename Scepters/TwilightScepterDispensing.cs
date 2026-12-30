using ArcTwilightForest.Gear;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Scepters;

internal sealed class TwilightScepterDispensing : AbstractProjectileDispenseBehavior
{
    public override ItemInstance Execute(BlockSource blockSource, ItemInstance itemInstance,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        if (Wear.IsSpent(itemInstance))
        {
            outcome = DefaultDispenseItemBehaviorOutcome.Failure;
            return itemInstance;
        }

        ItemInstance scepter = itemInstance.Copy();
        base.Execute(blockSource, itemInstance, ref outcome);
        Wear.Spend(scepter, 1, null);
        return scepter;
    }

    public override IProjectile GetProjectile(Level level, IPosition position, ItemInstance itemInstance)
    {
        var bolt = new TwilightBolt(level);
        bolt.SetPos(position.GetX(), position.GetY(), position.GetZ());
        return bolt;
    }
}
