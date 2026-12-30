using ArcTwilightForest.Trees;
using ArcTwilightForest.Trees.Features;
using ArcTwilightForest.Woods;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Levels.Generation.Features.Trees;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal static class AtriumTrees
{
    private const int Tries = 100;
    private const int LowestJungleTree = 4;
    private const int JungleTreeRange = 7;

    private static readonly Feature s_oak = new TreeFeature(false);
    private static readonly Feature s_birch = new BirchFeature(false, false);
    private static readonly Feature s_twilightOak = MakeOak(TwilightTrees.OakLeaves);
    private static readonly Feature s_rainbowOak = MakeOak(TwilightTrees.RainbowOakLeaves);

    internal static void Grow(Level level, Random random, BlockPos pos)
    {
        Feature tree = random.NextInt(5) switch
        {
            1 => MakeJungleTree(random),
            2 => s_birch,
            3 => s_twilightOak,
            4 => s_rainbowOak,
            _ => s_oak
        };
        for (int i = 0; i < Tries && !tree.Place(level, random, pos); ++i)
        {
        }
    }

    private static Feature MakeOak(TwilightLeafBlock leaves) =>
        new OakFeature(TreePalette.Of(TwilightWoods.TwilightOak, leaves), new TreeClearance(1, 0, 1), false);

    private static Feature MakeJungleTree(Random random) => new TreeFeature(false,
        LowestJungleTree + random.NextInt(JungleTreeRange), GameBlocks.JungleLog.DefaultBlockState,
        GameBlocks.JungleLeaves.DefaultBlockState, true);
}
