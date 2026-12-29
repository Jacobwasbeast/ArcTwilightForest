using System;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Castle;

internal sealed class AdherentRenderer : ForestMobRenderer
{
    private const float Shadow = 0.625f;
    private const float Height = 0.125f;
    private const float BobHeight = 0.1f;
    private const float BobRate = 0.133f;

    internal AdherentRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new AdherentModel(), Shadow,
        new MobTextures("adherent"))
    {
    }

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Translatef(0.0f,
        -Height - MathF.Sin((entity.TickCount + partialTicks) * BobRate) * BobHeight, 0.0f);
}
