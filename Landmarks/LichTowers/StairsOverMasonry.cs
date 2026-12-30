using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class StairsOverMasonry : BlockChange
{
    private static readonly Tag<Block> s_stoneBricks = TagRegistry.Block(new Identifier("minecraft:stone_bricks"));

    private StairsOverMasonry()
    {
    }

    internal static StairsOverMasonry Rule { get; } = new();

    internal override BlockState Change(Level level, BlockPos pos, BlockState state) =>
        state.GetBlock() == GameBlocks.PolishedAndesiteStairs &&
        s_stoneBricks.Contains(level.GetBlockState(pos).GetBlock())
            ? null
            : state;
}
