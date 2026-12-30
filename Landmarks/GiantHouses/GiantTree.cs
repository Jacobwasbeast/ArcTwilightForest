using ArcTwilightForest.Clouds;
using ArcTwilightForest.Giants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.GiantHouses;

internal sealed class GiantTree : LandmarkPiece
{
    private const int Shift = 8;
    private const int Width = 20;
    private const int Height = 28;

    internal GiantTree(int x, int z)
        : base(Measure((x & -GiantHouse.Block) - Shift, (z & -GiantHouse.Block) - Shift), Direction.South)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        BlockState leaves = TwilightGiants.Leaves.DefaultBlockState;
        canvas.Fill(leaves, 0, 12, 0, 19, 19, 19);
        canvas.Fill(leaves, 4, 20, 4, 15, 23, 15);
        canvas.Fill(leaves, 8, 24, 4, 11, 27, 15);
        canvas.Fill(leaves, 4, 24, 8, 15, 27, 11);
        canvas.Fill(TwilightGiants.Log.DefaultBlockState, 8, 0, 8, 11, 23, 11);
        canvas.Fill(TwilightClouds.Fluffy.DefaultBlockState, 8, -4, 8, 11, -1, 11);
    }

    private static BoundingBox Measure(int x, int z) => new(x, GiantHouseStyle.Altitude, z, x + Width,
        GiantHouseStyle.Altitude + Height, z + Width);
}
