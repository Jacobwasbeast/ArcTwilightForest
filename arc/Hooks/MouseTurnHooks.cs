using Arc;
using ArcTwilightForest.Rendering.Travellers;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(GameRenderer))]
public static class MouseTurnHooks
{
    [WrapCall("ApplyMouseLook", "Entity::Turn")]
    public static bool Turning(Entity player, ref float yRotDelta, ref float xRotDelta)
    {
        float share = GoggleZoom.FindTurnShare(player);
        yRotDelta *= share;
        xRotDelta *= share;
        return true;
    }
}
