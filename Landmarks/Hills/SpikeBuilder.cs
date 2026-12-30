using System;
using Arc.Api.Tags;
using ArcTwilightForest.Terrain.Decoration;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Hills;

internal static class SpikeBuilder
{
    internal const int AnyHeight = int.MaxValue;
    private const int Clearance = 4;
    private const float Slimness = 4.5f;

    private static readonly Tag<Block> s_ground = TagRegistry.Block(TwilightRegistry.Id("supports_stalagmites"));

    internal static bool Grow(Level level, BlockPos foot, Spike spike, Random random, bool isHanging, int highest)
    {
        int shortest = (int)(spike.Longest * spike.Shortest);
        int longest = Math.Min(spike.Longest, highest);
        int length = shortest + random.NextInt(spike.Longest - shortest + 1);
        if (longest < Math.Max(shortest, 1))
            return false;
        length = Math.Min(length, MeasureRoom(level, foot, length, isHanging ? -1 : 1));
        if (length < shortest || length > longest || !isHanging && !IsFirm(level.GetBlockState(foot.Below(2))))
            return false;
        int radius = (int)(length / Slimness);
        for (int x = -radius; x <= radius; ++x)
        {
            for (int z = -radius; z <= radius; ++z)
            {
                int distance = (int)(Math.Max(Math.Abs(x), Math.Abs(z)) + Math.Min(Math.Abs(x), Math.Abs(z)) * 0.5f);
                int height = distance == 0 ? length : random.NextInt((int)(length / (distance + 0.25f)));
                PlaceColumn(level, foot.Offset(x, 0, z), height, spike.Block.DefaultBlockState, isHanging);
            }
        }

        return true;
    }

    private static int MeasureRoom(Level level, BlockPos foot, int length, int step)
    {
        int buried = 0;
        while (buried < length - 1 && !TreeSpace.IsGround(level.GetBlockState(foot.Above(buried * step))))
            ++buried;
        int room = 0;
        while (room < length - buried + Clearance - 1 &&
               TreeSpace.IsGround(level.GetBlockState(foot.Above((buried + room + 1) * step))))
            ++room;
        return buried + room;
    }

    private static bool IsFirm(BlockState ground) =>
        s_ground.Contains(ground.GetBlock()) || TreeSpace.IsGround(ground) && ground.IsSolidRender();

    private static void PlaceColumn(Level level, BlockPos foot, int height, BlockState state, bool isHanging)
    {
        for (int i = -1; i < height; ++i)
        {
            BlockPos pos = isHanging ? foot.Below(i) : foot.Above(i);
            if ((!isHanging || pos.Y < level.GetHeightmapHeight(pos.X, pos.Z)) &&
                TreeSpace.IsGround(level.GetBlockState(pos)))
                ForestEdits.Set(level, pos, state);
        }
    }
}
