using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Rendering.Drawing;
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
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Rotatef(QuarterTurn - ProjectilePose.GetYaw(entity, partialTick), 0.0f, 1.0f, 0.0f);
        LooseBlock.Draw(entity, ((ThrownBlock)entity).Block);
        GlStateManager.PopMatrix();
        base.Render(entity, x, y, z, yaw, partialTick);
    }
}
