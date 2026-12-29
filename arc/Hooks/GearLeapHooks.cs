using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Blocks;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LivingEntity))]
public static class GearLeapHooks
{
    [Inject("JumpFromGround", At.Return)]
    public static void Jumping(LivingEntity self, ref CallbackInfo ci) => self.Yd += HighJump.FindLift(self);

    [Inject("JumpInWater", At.Head)]
    public static void JumpingInWater(LivingEntity self, ref CallbackInfo ci)
    {
        if (WaterWalk.Leaps(self))
            ci.Cancel();
    }

    [Inject("CalculateFallDamage", At.Head)]
    public static void Falling(LivingEntity self, ref float fallDistance, float damageMultiplier,
        ref CallbackInfo ci, ref int result) => fallDistance -= HighJump.FindSafety(self);

    [Inject("CanStandOnFluid", At.Return)]
    public static void Standing(LivingEntity self, Material fluid, ref CallbackInfo ci, ref bool result) =>
        result = result || WaterWalk.Holds(self, fluid);
}
