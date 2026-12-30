using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class UndergroundPlantFeature : Feature
{
    private const int SkipOdds = 6;
    private const int RareOdds = 10;
    private const int Drift = 4;

    private readonly BlockState _plant;
    private readonly int _most;

    internal UndergroundPlantFeature(BlockState plant, int most) : base(false)
    {
        _plant = plant;
        _most = most;
    }

    internal BlockState Rare { get; init; }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int placed = 0;
        int x = origin.X;
        int z = origin.Z;
        for (int y = origin.Y; y > 0 && placed < _most; --y)
        {
            var pos = new BlockPos(x, y, z);
            if (!level.IsEmptyBlock(pos) || random.NextInt(SkipOdds) == 0)
            {
                x = origin.X + random.NextInt(Drift) - random.NextInt(Drift);
                z = origin.Z + random.NextInt(Drift) - random.NextInt(Drift);
                continue;
            }

            BlockState plant = Rare != null && random.NextInt(RareOdds) == 0 ? Rare : _plant;
            if (!plant.GetBlock().MayPlace(level, pos))
                continue;
            ForestEdits.Set(level, pos, plant);
            ++placed;
        }

        return placed > 0;
    }
}
