using ArcTwilightForest.Gear;
using ConsolesForever.Blocks.Dispensing;
using ConsolesForever.Core;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Projectiles;

internal sealed class MoonwormQueenDispensing : AbstractProjectileDispenseBehavior
{
    public override ItemInstance Execute(BlockSource blockSource, ItemInstance itemInstance,
        ref DefaultDispenseItemBehaviorOutcome outcome)
    {
        if (Wear.GetLeft(itemInstance) < MoonwormQueenItem.ShotCost)
        {
            outcome = DefaultDispenseItemBehaviorOutcome.Failure;
            return itemInstance;
        }

        ItemInstance queen = itemInstance.Copy();
        base.Execute(blockSource, itemInstance, ref outcome);
        Wear.Spend(queen, MoonwormQueenItem.ShotCost, null);
        return queen;
    }

    public override IProjectile GetProjectile(Level level, IPosition position, ItemInstance itemInstance)
    {
        var shot = new MoonwormShot(level);
        shot.SetPos(position.GetX(), position.GetY(), position.GetZ());
        return shot;
    }
}
