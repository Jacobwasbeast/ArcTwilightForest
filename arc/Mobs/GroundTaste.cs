using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs;

internal readonly record struct GroundTaste(float Leaves, float Logs, float Soil)
{
    private const float Half = 0.5f;

    private static readonly Tag<Block> s_leaves = TagRegistry.Block(new Identifier("minecraft:leaves"));
    private static readonly Tag<Block> s_logs = TagRegistry.Block(new Identifier("minecraft:logs"));
    private static readonly Tag<Block> s_soil = TagRegistry.Block(new Identifier("minecraft:dirt"));

    internal static bool IsLeaves(BlockState state) => s_leaves.Contains(state.GetBlock());

    internal float Rate(Level level, BlockPos pos)
    {
        Block below = level.GetBlockState(pos.Below()).GetBlock();
        if (s_leaves.Contains(below))
            return Leaves;
        if (s_logs.Contains(below))
            return Logs;
        return s_soil.Contains(below) ? Soil : level.GetRawBrightness(pos) - Half;
    }
}
