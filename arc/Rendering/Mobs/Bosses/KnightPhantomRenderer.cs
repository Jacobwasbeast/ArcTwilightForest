using ArcTwilightForest.Mobs.Bosses.Stronghold;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Bosses;

internal sealed class KnightPhantomRenderer : ForestHumanoidRenderer
{
    private const float Shadow = 0.625f;
    private const float Size = 1.2f;
    private const float ChargingSize = 1.8f;
    private const float ShakeSpeed = 3.25f;
    private const float ShakeTurn = Mth.PI * 0.4f;

    internal KnightPhantomRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new KnightPhantomModel(),
        Shadow, "phantomskeleton") => WearArmour();

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        if (((KnightPhantom)entity).IsShown)
            base.Render(entity, x, y, z, yaw, partialTick);
    }

    public override void SetupRotations(LivingEntity entity, float ageInTicks, float rotationYaw, float partialTicks)
    {
        if (!entity.IsAlive())
            rotationYaw += Mth.Cos(entity.TickCount * ShakeSpeed) * ShakeTurn;
        base.SetupRotations(entity, ageInTicks, rotationYaw, partialTicks);
    }

    public override float GetFlipDegrees(LivingEntity entity) => 0.0f;

    public override void Scale(LivingEntity entity, float partialTicks)
    {
        float size = ((KnightPhantom)entity).IsCharging ? ChargingSize : Size;
        GlStateManager.Scalef(size, size, size);
    }
}
