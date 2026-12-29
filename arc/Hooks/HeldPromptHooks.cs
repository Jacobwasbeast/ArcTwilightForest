using Arc;
using ArcTwilightForest.Mobs.Mounts;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Tooltips))]
public static class HeldPromptHooks
{
    [WrapCall("SetInteractTooltips", "Entity::IsPassenger", Ordinal = 1)]
    public static bool OfferingDismount(Entity entity, ref bool result)
    {
        if (entity is not Player player || !HostileGrip.IsHeld(player))
            return true;
        result = false;
        return false;
    }
}
