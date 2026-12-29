using ArcTwilightForest.Mobs.Monsters.Rising;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Rising;

internal sealed class RisingZombieRenderer : HumanoidMobRenderer
{
    private const float Shadow = 0.5f;
    private const float DigTicks = 80.0f;
    private const float StandTicks = 40.0f;
    private const float DigTilt = 120.0f;
    private const float StandTilt = -30.0f;
    private const float Waist = 1.0f;

    private static readonly ResourceLocation s_texture = new(TextureName.MobZombie);

    internal RisingZombieRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new RisingZombieModel(), Shadow)
    {
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => s_texture;

    public override float GetFlipDegrees(LivingEntity entity) => 0.0f;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        ShadowRadius = Shadow * ((RisingZombie)entity).Ticks / RisingZombie.RisenTicks;
        base.Render(entity, x, y, z, yaw, partialTick);
    }

    public override void SetupRotations(LivingEntity entity, float ageInTicks, float rotationYaw, float partialTicks)
    {
        base.SetupRotations(entity, ageInTicks, rotationYaw, partialTicks);
        float ticks = ((RisingZombie)entity).Ticks + partialTicks;
        float buried = 1.0f - Mth.Clamp(ticks / DigTicks, 0.0f, 1.0f);
        float crouched = 1.0f - Mth.Clamp((ticks - DigTicks) / StandTicks, 0.0f, 1.0f);
        GlStateManager.Translatef(0.0f, Waist - buried - crouched, 0.0f);
        GlStateManager.Rotatef(DigTilt * buried + StandTilt * crouched, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -Waist, 0.0f);
    }
}
