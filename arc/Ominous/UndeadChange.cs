using System.Collections.Generic;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Trinkets;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;

namespace ArcTwilightForest.Ominous;

internal static class UndeadChange
{
    private static readonly Dictionary<string, ResourceLocation> s_changes = new()
    {
        ["minecraft:horse"] = new ResourceLocation("minecraft:zombie_horse"),
        ["minecraft:piglin"] = new ResourceLocation("minecraft:zombified_piglin"),
        ["minecraft:villager"] = new ResourceLocation("minecraft:zombie_villager")
    };

    internal static bool AllowDeath(LivingEntity entity, DamageSource source, float amount) =>
        source != TwilightDamage.OminousFire ||
        !s_changes.TryGetValue(entity.GetEncodeId(), out ResourceLocation undead) ||
        !EntityChange.TryChange(entity, undead);
}
