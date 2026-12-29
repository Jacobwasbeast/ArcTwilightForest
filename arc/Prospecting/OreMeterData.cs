using System.Collections.Generic;
using Arc.Api.Tags;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Prospecting;

internal static class OreMeterData
{
    internal const int MostRange = 2;
    internal const string RangeKey = "Range";
    internal const string ChunkXKey = "X";
    internal const string ChunkZKey = "Z";
    internal const string TotalKey = "Total";
    internal const string OresKey = "Ores";
    internal const string BlockKey = "Block";
    internal const string CountKey = "Count";
    private const string ResultKey = "OreData";
    private const string FilterKey = "OreFilter";
    private const string ScanKey = "OreScan";
    private const string ScanEndKey = "OreScanEnd";
    private const string SearchRangeKey = "OreRange";
    private const int FirstRange = 1;

    private static readonly Tag<Block> s_ores = TagRegistry.Block(new Arc.Api.Util.Identifier("c:ores"));

    internal static bool IsScanning(ItemInstance meter) => meter.Tag != null && meter.Tag.Contains(ScanKey);

    internal static long GetScanEnd(ItemInstance meter) => meter.Tag.GetLong(ScanEndKey);

    internal static int GetRange(ItemInstance meter) =>
        meter.Tag != null && meter.Tag.Contains(SearchRangeKey) ? meter.Tag.GetInt(SearchRangeKey) : FirstRange;

    internal static CompoundTag GetResult(ItemInstance meter) =>
        meter.Tag != null && meter.Tag.Contains(ResultKey) ? meter.Tag.GetCompound(ResultKey) : null;

    internal static Block GetFilter(ItemInstance meter) =>
        meter.Tag != null && meter.Tag.Contains(FilterKey)
            ? Block.BlockRegistry.Get(new ResourceLocation(meter.Tag.GetString(FilterKey)))
            : null;

    internal static void SetRange(ItemInstance meter, int range) => Open(meter).PutInt(SearchRangeKey, range);

    internal static void SetFilter(ItemInstance meter, Block block) =>
        Open(meter).PutString(FilterKey, Block.BlockRegistry.GetKey(block).ToString());

    internal static bool HasMemory(ItemInstance meter) =>
        meter.Tag != null && (meter.Tag.Contains(ResultKey) || meter.Tag.Contains(FilterKey));

    internal static void Wipe(ItemInstance meter)
    {
        meter.Tag.Remove(ResultKey);
        meter.Tag.Remove(FilterKey);
    }

    internal static void Begin(ItemInstance meter, Level level, int chunkX, int chunkZ)
    {
        int range = GetRange(meter);
        CompoundTag tag = Open(meter);
        tag.PutInt(ScanKey, OreScans.Begin(new OreScan(chunkX, chunkZ, range)));
        tag.PutLong(ScanEndKey, level.GetGameTime() + OreScan.TicksFor(range));
    }

    internal static void Step(ItemInstance meter, Level level)
    {
        int id = meter.Tag.GetInt(ScanKey);
        OreScan scan = OreScans.Find(id);
        if (scan != null)
        {
            scan.Step(level);
            if (!scan.IsDone)
                return;
            OreScans.End(id);
            meter.Tag.Put(ResultKey, Describe(scan, GetFilter(meter), level));
        }

        meter.Tag.Remove(ScanKey);
        meter.Tag.Remove(ScanEndKey);
    }

    private static CompoundTag Describe(OreScan scan, Block filter, Level level)
    {
        var result = new CompoundTag();
        result.PutInt(RangeKey, scan.Range);
        result.PutInt(ChunkXKey, scan.ChunkX);
        result.PutInt(ChunkZKey, scan.ChunkZ);
        result.PutInt(TotalKey, scan.GetVolume(level));
        var ores = new ListTag();
        if (filter != null)
        {
            ores.Add(Describe(filter, scan.Counts.GetValueOrDefault(filter)));
        }
        else
        {
            foreach (KeyValuePair<Block, int> found in scan.Counts)
                if (s_ores.Contains(found.Key))
                    ores.Add(Describe(found.Key, found.Value));
        }

        result.Put(OresKey, ores);
        return result;
    }

    private static CompoundTag Describe(Block block, int count)
    {
        var line = new CompoundTag();
        line.PutString(BlockKey, Block.BlockRegistry.GetKey(block).ToString());
        line.PutInt(CountKey, count);
        return line;
    }

    private static CompoundTag Open(ItemInstance meter) => meter.Tag ??= new CompoundTag();
}
