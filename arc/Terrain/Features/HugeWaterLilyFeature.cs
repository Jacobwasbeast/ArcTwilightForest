using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class HugeWaterLilyFeature : Feature
{
    private const int Tries = 4;
    private const int Spread = 8;
    private const int Rise = 4;

    internal HugeWaterLilyFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        for (int i = 0; i < Tries; ++i)
        {
            BlockPos pos = origin.Offset(random.NextInt(Spread) - random.NextInt(Spread),
                random.NextInt(Rise) - random.NextInt(Rise), random.NextInt(Spread) - random.NextInt(Spread));
            if (level.IsEmptyBlock(pos) && level.GetBlock(pos.Below()) == GameBlocks.Water)
                ForestEdits.Set(level, pos, TwilightRegistry.FindBlock("huge_water_lily").DefaultBlockState);
        }

        return true;
    }
}
