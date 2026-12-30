using Arc;
using ArcTwilightForest.Travellers;
using ConsolesForever.Entities;
using ConsolesForever.Items.Enchantments;
using System;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(EnchantmentHelper))]
public static class GearSwimmingHooks
{
    private const int BreathLevel = 3;
    private const int StrideLevel = 3;

    [Inject("GetRespiration", At.Return)]
    public static void Breathing(LivingEntity entity, ref CallbackInfo ci, ref int result)
    {
        if (Upgrades.AquaticAgility.IsWorking(entity))
            result = Math.Max(result, BreathLevel);
    }

    [Inject("HasAquaAffinity", At.Return)]
    public static void Digging(LivingEntity entity, ref CallbackInfo ci, ref bool result) =>
        result = result || Upgrades.AquaticAgility.IsWorking(entity);

    [Inject("GetDepthStrider", At.Return)]
    public static void Striding(LivingEntity entity, ref CallbackInfo ci, ref int result)
    {
        if (TravellersItem.IsWorn(entity, TravellersGear.Vest))
            result = Math.Max(result, StrideLevel);
    }
}
