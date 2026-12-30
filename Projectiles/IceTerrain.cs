using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building.Falling;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Projectiles;

internal static class IceTerrain
{
    private const int DeepestSnow = 8;

    private static readonly Tag<Block> s_buried =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":ice_bomb_replaceables"));

    internal static void Freeze(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        Block block = state.GetBlock();
        if (block == Blocks.Water || block == Blocks.FlowingWater)
            level.SetBlockAndUpdate(pos, Blocks.Ice.DefaultBlockState);
        else if (state == Blocks.Lava.DefaultBlockState)
            level.SetBlockAndUpdate(pos, Blocks.Obsidian.DefaultBlockState);
        else if (level.IsEmptyBlock(pos))
            Cover(level, pos, state);
        else if (s_buried.Contains(block))
            Cover(level, pos, Blocks.Air.DefaultBlockState);
        else if (block == Blocks.Snow && state.GetValue(SnowLayerBlock.Layers) < DeepestSnow)
            level.SetBlockAndUpdate(pos,
                state.SetValue(SnowLayerBlock.Layers, state.GetValue(SnowLayerBlock.Layers) + 1));
    }

    private static void Cover(Level level, BlockPos pos, BlockState otherwise)
    {
        BlockState cover = Blocks.Snow.MayPlace(level, pos) ? Blocks.Snow.DefaultBlockState : otherwise;
        if (cover != level.GetBlockState(pos))
            level.SetBlockAndUpdate(pos, cover);
    }
}
