using ArcTwilightForest.Trees;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class DarkPatchFeature : PlantPatchFeature
{
    internal DarkPatchFeature(BlockState plant) : base(plant)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        return TreeSpace.FindSoil(level, origin, TerrainHeights.SeaLevel - 1, out BlockPos foot) &&
               base.Place(level, random, foot);
    }
}
