using ArcTwilightForest.Gear;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Bows;

public sealed class IceBowItem : ForestBowItem
{
    public override bool IsValidRepairItem(ItemInstance itemInstance, ItemInstance repairItem) =>
        GearMetal.Ice.Repairs(repairItem);

    protected override Arrow Fletch(Level level, Player player, Arrow plain) => new IceArrow(level, player, plain);
}
