using ArcTwilightForest.Mobs.Bosses.AuroraPalace;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class SnowQueenRenderer : ForestHumanoidRenderer
{
    private const float Shadow = 0.625f;
    private const float Size = 1.2f;
    private const double IceMiddle = 0.5;

    internal SnowQueenRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new SnowQueenModel(), Shadow,
        "snowqueen")
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        base.Render(entity, x, y, z, yaw, partialTick);
        BindTexture(Textures.BlocksLocation);
        foreach (IceShield ice in ((SnowQueen)entity).Ice)
        {
            double right = x + Way(ice.Xo, ice.X, partialTick) - Way(entity.Xo, entity.X, partialTick);
            double up = y + Way(ice.Yo, ice.Y, partialTick) - Way(entity.Yo, entity.Y, partialTick) + IceMiddle;
            double back = z + Way(ice.Zo, ice.Z, partialTick) - Way(entity.Zo, entity.Z, partialTick);
            GlStateManager.PushMatrix();
            GlStateManager.Translatef((float)right, (float)up, (float)back);
            Minecraft.GetInstance().BlockRenderer.RenderSingleBlock(Blocks.PackedIce.DefaultBlockState, 1.0f, 1.0f,
                true);
            GlStateManager.PopMatrix();
        }
    }

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Scalef(Size, Size, Size);

    private static double Way(double from, double to, float share) => from + (to - from) * share;
}
