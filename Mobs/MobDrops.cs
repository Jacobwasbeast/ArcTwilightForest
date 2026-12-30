using ConsolesForever.Core;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Loot;

namespace ArcTwilightForest.Mobs;

internal static class MobDrops
{
    internal static void Spill(Mob mob, ResourceLocation table, DamageSource source, float height)
    {
        LootTableContext context = new LootTableContextBuilder(mob.Level).WithLootedEntity(mob)
            .WithDamageSource(source).Build();
        foreach (ItemInstance stack in mob.Level.LootTables.Get(table).GetRandomItems(mob.GetRandom(), context))
            mob.SpawnAtLocation(stack, height);
    }
}
