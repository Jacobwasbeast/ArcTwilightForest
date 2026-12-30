using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class StairTower : CastlePiece
{
    private const int Radius = 4;
    private const int Length = 9;
    private const int Height = 51;
    private const int LowerFlights = 5;
    private const int UpperFlights = 7;
    private const int UpperStart = 18;

    internal StairTower(int depth, BlockPos pos, Direction facing)
        : base(depth, Center(pos, Radius, Height - 1), facing)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        CastleBlocks.BuildHall(canvas, 0, 0, 0, 8, 49, 8);
        KeepTowers.Decorate(canvas, MakeRandom(canvas.Level), CastleColour.Yellow, Length, Height);
        canvas.Fill(CastleColour.Yellow.Door, 0, 1, 1, 0, 3, 2);
        BuildFlights(canvas, Rotation.Clockwise180, 1, LowerFlights);
        canvas.Fill(CastleColour.Yellow.Door, 1, 18, 0, 2, 20, 0);
        canvas.Fill(CastleBlocks.Brick, 1, 17, 1, 3, 17, 3);
        BlockState stair = CastleBlocks.MakeStair(Direction.South);
        for (int i = 0; i < 2; ++i)
        {
            canvas.Fill(stair, 1, 17 - i, 4 + i, 2, 17 - i, 4 + i);
            canvas.Fill(CastleBlocks.Brick, 1, 16 - i, 4 + i, 2, 16 - i, 4 + i);
        }

        canvas.Fill(CastleColour.Violet.Door, 1, 39, 0, 2, 41, 0);
        BuildFlights(canvas, Rotation.None, UpperStart, UpperFlights);
        canvas.Fill(CastleBlocks.Brick, 1, 38, 1, 3, 38, 5);
        canvas.Fill(CastleBlocks.Fence, 3, 39, 1, 3, 39, 5);
    }

    private static void BuildFlights(PieceCanvas canvas, Rotation turn, int start, int flights)
    {
        for (int flight = 0; flight < flights; ++flight)
        {
            PieceCanvas side = canvas.Turn(turn);
            int y = start + flight * 3;
            for (int i = 0; i < 3; ++i)
            {
                side.Fill(CastleBlocks.MakeStair(Direction.West), 3 + i, y + i, 1, 3 + i, y + i, 2);
                side.Fill(CastleBlocks.Brick, 3 + i, y + i - 1, 1, 3 + i, y + i - 1, 2);
            }

            side.Fill(CastleBlocks.Brick, 6, y + 2, 1, 7, y + 2, 2);
            turn = turn.GetRotated(Rotation.Clockwise90);
        }
    }
}
