using System;
using ArcTwilightForest.Jars;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;

namespace ArcTwilightForest.Rendering.Jars;

internal sealed class JarRenderer : BlockEntityRenderer
{
    private const float HalfTurn = 180.0f;
    private const float DegreesPerRadian = 180.0f / MathF.PI;
    private const float NodReach = 0.015625f * DegreesPerRadian;
    private const float ShakeReach = 0.125f * DegreesPerRadian;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var jar = (JarBlockEntity)blockEntity;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y, (float)z + 0.5f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        Wobble(jar.Wobble, jar.GetWobbleProgress(a));
        GlStateManager.Translatef(-0.5f, 0.0f, -0.5f);
        JarParts.Draw(jar.Lid);
        if (jar is MasonJarBlockEntity mason)
            JarParts.DrawContents(mason.GetItem(0), null, mason.Degrees);
        GlStateManager.PopMatrix();
    }

    private static void Wobble(JarWobble wobble, float progress)
    {
        if (wobble == JarWobble.None || progress is < 0.0f or > 1.0f)
            return;
        if (wobble == JarWobble.Shake)
        {
            GlStateManager.Rotatef(MathF.Sin(-progress * 3.0f * MathF.PI) * ShakeReach * (1.0f - progress), 0.0f, 1.0f,
                0.0f);
            return;
        }

        float turn = progress * MathF.Tau;
        GlStateManager.Rotatef(-1.5f * (MathF.Cos(turn) + 0.5f) * MathF.Sin(turn / 2.0f) * NodReach, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(MathF.Sin(turn) * NodReach, 0.0f, 0.0f, 1.0f);
    }
}
