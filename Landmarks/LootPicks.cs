using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Loot;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks;

internal static class LootPicks
{
    internal static ItemInstance PickFirst(Level level, string table, Random random)
    {
        LootTableContext context = new LootTableContextBuilder(level).Build();
        LootTable loot = level.LootTables.Get(new ResourceLocation(TwilightForestMod.Id, table));
        foreach (ItemInstance stack in loot.GetRandomItems(random, context))
            return stack;
        return ItemInstance.Empty;
    }
}
