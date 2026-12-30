using ArcTwilightForest.Woods;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class WingTimber
{
    private const int Spacing = 4;
    private const int Left = 2;
    private const int Right = 6;

    private static BlockState Log => TwilightWoods.Dark.Log.DefaultBlockState;

    internal static void Build(PieceCanvas canvas, Random random, int size, int height, string loot)
    {
        int top = height - 1;
        Rotation turn = Rotation.None;
        for (int y = Spacing; y < top; y += Spacing)
        {
            turn = turn.GetRotated(Rotation.Clockwise90);
            PieceCanvas floor = canvas.Turn(turn);
            if (y >= top - Spacing && loot != null)
            {
                BuildFloor(floor, size, y);
                TowerTreasure.Build(canvas, Log, size, y, loot);
            }
            else
                BuildBeams(floor, random, size, y);
        }
    }

    private static void BuildFloor(PieceCanvas canvas, int size, int y)
    {
        for (int x = 1; x < size - 1; ++x)
        for (int z = 1; z < size - 1; ++z)
            canvas.Set(Timbers.Lay(Log, x < z ? Direction.South : Direction.East), x, y, z);
        BuildLadder(canvas, Left, y, Left, Direction.West);
        BuildLadder(canvas, Right, y, Right, Direction.East);
        canvas.Set(TowerBlocks.Air, Left + 1, y, Left);
        canvas.Set(TowerBlocks.Air, Right - 1, y, Right);
    }

    private static void BuildBeams(PieceCanvas canvas, Random random, int size, int y)
    {
        BlockState beam = Timbers.Lay(Log, Direction.South);
        canvas.Fill(beam, Left, y, 1, Left, y, size - 2);
        canvas.Fill(beam, Right, y, 1, Right, y, size - 2);
        int bridge = Left + 1 + random.NextInt(Right - Left - 1);
        canvas.Fill(Timbers.Lay(Log, Direction.East), Left + 1, y, bridge, Right - 1, y, bridge);
        BuildLadder(canvas, Left, y, random.NextBoolean() ? Left : Right, Direction.West);
        BuildLadder(canvas, Right, y, random.NextBoolean() ? Left : Right, Direction.East);
    }

    private static void BuildLadder(PieceCanvas canvas, int x, int y, int z, Direction facing) =>
        Timbers.BuildLadder(canvas, Log, x, y, z, facing, Spacing);
}
