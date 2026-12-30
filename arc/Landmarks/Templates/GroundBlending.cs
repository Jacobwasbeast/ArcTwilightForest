using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class GroundBlending : BlockChange
{
    private static readonly Tag<Block> s_soil = TagRegistry.Block(new Identifier("minecraft", "dirt"));

    private GroundBlending()
    {
    }

    internal static GroundBlending Rule { get; } = new();

    internal override BlockState Change(Level level, BlockPos pos, BlockState state)
    {
        if (state.GetBlock() != GameBlocks.GrassBlock)
            return state;
        if (s_soil.Contains(level.GetBlockState(pos).GetBlock()) || !level.IsEmptyBlock(pos.Above()))
            return null;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            Block block = level.GetBlockState(pos.Relative(side)).GetBlock();
            if (block == GameBlocks.GrassBlock)
                return state;
            if (block == GameBlocks.Podzol || block == GameBlocks.Mycelium || block == GameBlocks.GrassPath ||
                block == GameBlocks.CoarseDirt || block == TwilightRegistry.FindBlock("uberous_soil"))
                return block.DefaultBlockState;
        }

        return state;
    }
}
