using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Tower;

internal sealed class CarminiteGolemRenderer : ForestMobRenderer
{
    private const float Shadow = 0.75f;
    private const float Sway = 6.5f;
    private const float SwayStart = 6.0f;
    private const float Period = 13.0f;
    private const float Still = 0.01f;

    internal CarminiteGolemRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new CarminiteGolemModel(),
        Shadow, new MobTextures("carminitegolem"))
    {
    }

    public override void SetupRotations(LivingEntity entity, float ageInTicks, float rotationYaw, float partialTicks)
    {
        base.SetupRotations(entity, ageInTicks, rotationYaw, partialTicks);
        if (entity.AnimationSpeed < Still)
            return;
        float walk = entity.AnimationPosition - entity.AnimationSpeed * (1.0f - partialTicks) + SwayStart;
        GlStateManager.Rotatef(Sway * CarminiteGolemModel.Wave(walk, Period), 0.0f, 0.0f, 1.0f);
    }
}
