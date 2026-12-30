using ArcTwilightForest.Landmarks.Hills;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class StoneSpikeFeature : Feature
{
    internal StoneSpikeFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin) =>
        SpikeBuilder.Grow(level, origin, SpikeKinds.Stone, random, false, SpikeBuilder.AnyHeight);
}
