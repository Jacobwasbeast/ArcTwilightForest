using Arc;
using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(EntityPicker))]
public static class HostileRiderHitHooks
{
    [WrapCall("PickAlongView", "Entity::GetRootVehicle", ExpectedMatches = 2)]
    public static bool ReachingCaptor(Entity entity, ref Entity result)
    {
        if (entity is not Player player || !HostileGrip.IsHeld(player))
            return true;
        result = player;
        return false;
    }
}
