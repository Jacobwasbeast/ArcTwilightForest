using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

internal static class Icefall
{
    private const int Height = 25;

    private static readonly Tag<Block> s_ice = TagRegistry.Block(new Identifier("minecraft:ice"));

    internal static void Around(AlphaYeti yeti, int range, int hangTime)
    {
        Random random = yeti.GetRandom();
        DropAbove(yeti,
            new BlockPos(Mth.Floor(yeti.X) + random.NextInt(range) - random.NextInt(range),
                Mth.Floor(yeti.Y + yeti.GetEyeHeight()),
                Mth.Floor(yeti.Z) + random.NextInt(range) - random.NextInt(range)), hangTime);
    }

    internal static void Onto(AlphaYeti yeti, int hangTime)
    {
        if (yeti.GetTarget() is { } target)
            DropAbove(yeti, new BlockPos(target), hangTime);
    }

    private static void DropAbove(AlphaYeti yeti, BlockPos pos, int hangTime)
    {
        Level level = yeti.Level;
        if (!Griefing.IsAllowed(level) || !level.HasChunkAt(pos))
            return;
        for (int i = 1; i < Height; ++i)
        {
            BlockPos ice = pos.Above(i);
            BlockState state = level.GetBlockState(ice);
            if (!s_ice.Contains(state.GetBlock()) || !level.IsEmptyBlock(ice.Below()))
                continue;
            level.RemoveBlock(ice);
            level.AddEntity(new FallingIce(level, ice, state, hangTime));
            return;
        }
    }
}
