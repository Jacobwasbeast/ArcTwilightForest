using System;
using ArcTwilightForest.Spawners;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Spawners;

internal sealed class SinisterSpawnerRenderer : BlockEntityRenderer
{
    private const float Size = 0.53125f;
    private const float Lift = 0.4f;
    private const float SpinScale = 10.0f;
    private const float Tilt = 30.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        SinisterSpawner spawner = ((SinisterSpawnerEntity)blockEntity).Spawner;
        if (!spawner.HasMob() || spawner.GetOrCreateDisplayEntity(blockEntity.Level) is not { } mob)
            return;
        mob.SetLevel(blockEntity.Level);
        float size = Size / Math.Max(1.0f, Math.Max(mob.BbWidth, mob.BbHeight));
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + Lift, (float)z + 0.5f);
        GlStateManager.Rotatef((float)Mth.Lerp(spawner.MoSpin, spawner.Spin, a) * SpinScale, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -Lift, 0.0f);
        GlStateManager.Rotatef(-Tilt, 1.0f, 0.0f, 0.0f);
        GlStateManager.Scalef(size, size, size);
        mob.MoveTo(x, y, z, 0.0f, 0.0f);
        Minecraft.GetInstance().EntityRenderDispatcher.Render(mob, 0.0, 0.0, 0.0, 0.0f, a, false, false, true, false);
        GlStateManager.PopMatrix();
    }
}
