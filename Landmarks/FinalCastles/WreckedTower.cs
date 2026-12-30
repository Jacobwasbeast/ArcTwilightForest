using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class WreckedTower : DamagedTower
{
    internal WreckedTower(int depth, BlockPos pos, Direction facing, Random random) : base(depth, pos, facing, random)
    {
    }

    protected override int Bites => 4;

    internal override void Dress(LandmarkLayout layout) => layout.Add(new ThornVines(Depth, Box, Facing));

    protected override bool IsDestroyed(bool isBitten) => !isBitten;
}
