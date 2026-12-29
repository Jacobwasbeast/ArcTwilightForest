using ArcTwilightForest.Projectiles;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Projectiles;

internal sealed class ThrownBlockRenderer : EntityRenderer
{
    private const float Half = 0.5f;
    private const float QuarterTurn = 90.0f;

    internal ThrownBlockRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher) => ShadowRadius = Half;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        BlockState state = ((ThrownBlock)entity).Block;
        BlockRenderer renderer = Minecraft.GetInstance().BlockRenderer.BlockRenderer;
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        int floor = Mth.Floor(entity.Y);
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Rotatef(QuarterTurn - ProjectilePose.GetYaw(entity, partialTick), 0.0f, 1.0f, 0.0f);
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
        GlStateManager.PopMatrix();
        base.Render(entity, x, y, z, yaw, partialTick);
    }
}
