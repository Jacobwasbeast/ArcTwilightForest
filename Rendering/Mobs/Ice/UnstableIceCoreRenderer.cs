using System;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Ice;

internal sealed class UnstableIceCoreRenderer : IceRenderer
{
    private const float HalfTurn = 180.0f;
    private const float ShakeRate = 100.0f;
    private const float ShakeSize = 0.01f;
    private const float Widening = 0.4f;
    private const float Heightening = 0.1f;
    private const float FlashGain = 51.0f;
    private const int Opaque = 255;
    private const int White = 0x00FFFFFF;

    internal UnstableIceCoreRenderer(EntityRenderDispatcher dispatcher, float shadow) : base(dispatcher,
        new UnstableIceCoreModel(), shadow, "iceexploder")
    {
    }

    public override void SetupRotations(LivingEntity entity, float ageInTicks, float rotationYaw, float partialTicks) =>
        GlStateManager.Rotatef(HalfTurn - rotationYaw, 0.0f, 1.0f, 0.0f);

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        base.Scale(entity, partialTicks);
        if (entity.DeathTime <= 0)
            return;
        float shake = 1.0f + MathF.Sin(entity.DeathTime * ShakeRate) * entity.DeathTime * ShakeSize;
        float width = (1.0f + Widening) * shake;
        GlStateManager.Scalef(width, (1.0f + Heightening) / shake, width);
    }

    public override int GetOverlayColor(LivingEntity entity, float brightness, float partialTicks)
    {
        float time = entity.DeathTime + partialTicks;
        return entity.DeathTime <= 0 || (int)(time / 2.0f) % 2 == 0
            ? 0
            : Math.Min((int)(time * FlashGain), Opaque) << 24 | White;
    }
}
