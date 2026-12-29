using Arc;
using ArcTwilightForest.Rendering.Woods;
using ArcTwilightForest.Woods.Boats;
using ConsolesForever.Client.Renderer.Entities.Vehicles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(BoatRenderer))]
public static class BoatDrawingHooks
{
    [Inject("GetTextureLocation", At.Head)]
    public static void FindArt(BoatRenderer self, Entity entity, ref CallbackInfo ci, ref ResourceLocation result)
    {
        if (WoodBoats.Of((Boat)entity) is not { } build)
            return;
        result = BoatDrawing.GetArt(build.Wood);
        ci.Cancel();
    }

    [Inject("Render", At.Return)]
    public static void DrawChest(BoatRenderer self, Entity entity, double x, double y, double z, float yaw,
        float partialTick, ref CallbackInfo ci)
    {
        if (WoodBoats.Of((Boat)entity) is { HasChest: true } build)
            BoatDrawing.DrawChest(self, build.Wood, entity, x, y, z, yaw, partialTick);
    }
}
