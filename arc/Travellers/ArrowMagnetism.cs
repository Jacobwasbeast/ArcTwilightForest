using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;

namespace ArcTwilightForest.Travellers;

internal static class ArrowMagnetism
{
    private const int LongestFlight = 200;

    internal static bool Returns(AbstractRotatedItemProjectile arrow)
    {
        if (arrow.Level.IsClientSide || arrow.TickCount >= LongestFlight || arrow.Owner is not Player player ||
            !Upgrades.ArrowMagnetism.IsWorking(player))
            return false;
        bool isPayable = arrow.Pickup == AbstractRotatedItemProjectilePickup.Allowed;
        if (!isPayable && (arrow.Pickup != AbstractRotatedItemProjectilePickup.CreativeOnly || !player.IsCreative()))
            return false;
        if (isPayable && !player.Abilities.Instabuild && !player.Inventory.Add(arrow.GetPickupItem()))
            return false;
        arrow.Remove();
        return true;
    }
}
