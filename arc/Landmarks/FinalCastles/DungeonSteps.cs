using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class DungeonSteps : CastlePiece
{
    internal const int RoomDrop = 7;

    private const int Rise = 15;
    private const int Landing = 19;
    private const int Headroom = 6;

    internal DungeonSteps(int depth, BlockPos pos, Direction facing)
        : base(depth, Stretch(pos, facing, -2, -Rise, -3, 3, 0, 17), facing)
    {
    }

    internal DungeonSteps TurnBack() => new(Depth + 1, Locate(8, 0, 17), Facing.GetCounterClockWise());

    internal BlockPos FindBelow(int drop) => Locate(2, -drop, Landing);

    internal override void Build(PieceCanvas canvas)
    {
        BlockState stair = CastleBlocks.MakeStair(Direction.South);
        for (int z = 0; z < Rise; ++z)
        {
            int y = Rise - 1 - z;
            canvas.Fill(stair, 0, y, z, 4, y, z);
            canvas.Clear(0, y + 1, z, 4, y + Headroom, z);
        }

        canvas.Clear(0, 0, Rise, 4, 5, Landing);
    }
}
