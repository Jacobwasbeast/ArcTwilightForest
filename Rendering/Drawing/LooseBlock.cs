using ArcTwilightForest.Rendering.Projectiles;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Drawing;

internal static class LooseBlock
{
    private const float Half = 0.5f;

    internal static void Draw(Entity entity, BlockState state)
    {
        BlockRenderer renderer = Minecraft.GetInstance().BlockRenderer.BlockRenderer;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        int floor = Mth.Floor(entity.Y);
        GlStateManager.DisableLighting();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        renderer.LevelSource = new ShiftedLevelSource(entity.Level, Mth.Floor(entity.X), Mth.Floor(entity.Z));
        builder.Begin();
        builder.Offset(-Half, -floor, -Half);
        renderer.TesselateInWorldNoCulling(state, new BlockPos(0, floor, 0), null, null);
        builder.Offset(0.0f, 0.0f, 0.0f);
        builder.End();
        renderer.LevelSource = entity.Level;
        GlStateManager.EnableLighting();
    }
}
