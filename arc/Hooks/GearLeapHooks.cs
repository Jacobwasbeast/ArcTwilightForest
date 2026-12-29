using System;
using Arc;
using ArcTwilightForest.Travellers;
using ArcTwilightForest.Travellers.Moves;
using ConsolesForever.Blocks;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(LivingEntity))]
public static class GearLeapHooks
{
    [Inject("JumpFromGround", At.Return)]
    public static void Jumping(LivingEntity self, ref CallbackInfo ci)
    {
        self.Yd += HighJump.FindLift(self);
        if (self is Player player && Upgrades.SlimySoles.IsWorking(player))
            self.Yd = Math.Max(self.Yd, GearMotion.Of(player).Rebound);
    }

    [Inject("JumpInWater", At.Head)]
    public static void JumpingInWater(LivingEntity self, ref CallbackInfo ci)
    {
        if (WaterWalk.Leaps(self))
            ci.Cancel();
    }

    [Inject("CauseFallDamage", At.Head)]
    public static void Landing(LivingEntity self, float fallDistance, float damageMultiplier, ref CallbackInfo ci)
    {
        if (SlimySoles.Catches(self, fallDistance, damageMultiplier))
            ci.Cancel();
    }

    [Inject("CalculateFallDamage", At.Head)]
    public static void Falling(LivingEntity self, ref float fallDistance, float damageMultiplier,
        ref CallbackInfo ci, ref int result) => fallDistance -= HighJump.FindSafety(self) + DoubleJump.FindSafety(self);

    [Inject("CanStandOnFluid", At.Return)]
    public static void Standing(LivingEntity self, Material fluid, ref CallbackInfo ci, ref bool result) =>
        result = result || WaterWalk.Holds(self, fluid);
}
