using Arc;
using ArcTwilightForest.Rendering.Travellers;
using ConsolesForever.Client.Input;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Input))]
public static class StickTurnHooks
{
    [WrapCall("Tick", "Entity::InterpolateTurn")]
    public static bool Easing(Entity player, ref float yRotDelta, ref float xRotDelta)
    {
        float share = GoggleZoom.FindTurnShare(player);
        yRotDelta *= share;
        xRotDelta *= share;
        return true;
    }
}
