using System;
using ArcTwilightForest.Woods;
using ConsolesForever.Client.Renderer.Entities.Vehicles;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Woods;

internal static class BoatDrawing
{
    private const float ChestScale = 12.0f / 14.0f;
    private const float ChestSink = 3.0f / 16.0f;
    private const float ChestDepth = -0.9f;

    private static readonly ResourceLocation[] s_art = Array.ConvertAll(TwilightWoods.All,
        wood => new ResourceLocation(TwilightForestMod.Id, "entity/boat/" + wood.Species.Name));

    internal static ResourceLocation GetArt(WoodSet wood) => s_art[Array.IndexOf(TwilightWoods.All, wood)];

    internal static void DrawChest(BoatRenderer renderer, WoodSet wood, Entity boat, double x, double y, double z,
        float yaw, float partialTick)
    {
        GlStateManager.PushMatrix();
        renderer.SetupTranslation(x, y, z);
        renderer.SetupRotation(boat, yaw, partialTick);
        GlStateManager.Scalef(-ChestScale, -ChestScale, ChestScale);
        GlStateManager.Translatef(-0.5f, -ChestSink, ChestDepth);
        WoodChestDrawing.DrawSingle(WoodChestArt.Of(wood.Species, false).Single);
        GlStateManager.PopMatrix();
    }
}
