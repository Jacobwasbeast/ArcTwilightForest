using ArcTwilightForest.Trees;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class GroundedFeature : Feature
{
    private readonly Feature _tree;

    internal GroundedFeature(Feature tree) : base(false) => _tree = tree;

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        return TreeSpace.FindSoil(level, origin, 0, out BlockPos foot) && _tree.Place(level, random, foot);
    }
}
