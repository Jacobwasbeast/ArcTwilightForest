using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class WingFloors
{
    private const int Spacing = 4;
    private const int Turns = 3;

    internal static void Build(PieceCanvas canvas, Random random, int size, int height, int ground, string loot)
    {
        int top = height - 1;
        Rotation turn = Rotation.Values[(ground + Spacing) % Turns];
        for (int y = Spacing; y < top; y += Spacing)
        {
            turn = turn.GetRotated(Rotation.Clockwise180);
            PieceCanvas floor = canvas.Turn(turn);
            if (y >= top - Spacing)
            {
                BuildFull(canvas, size, y);
                if (loot != null)
                    TowerTreasure.Build(canvas, TowerBlocks.Encased, size, y, loot);
            }
            else
            {
                BuildHalf(floor, size, y);
                WingRooms.Furnish(floor, random, size, y);
            }

            BuildStairs(floor, size, y, size - 2, Spacing);
            if (size > WingTower.SmallSize)
                BuildStairs(floor, size, y, size - 3, Spacing);
        }

        BuildStairs(canvas.Turn(turn.GetRotated(Rotation.Clockwise180)), size, top, size - 2, Spacing);
    }

    internal static void BuildFull(PieceCanvas canvas, int size, int y)
    {
        canvas.Fill(TowerBlocks.Towerwood, 1, y, 1, size - 2, y, size - 2);
        canvas.Fill(TowerBlocks.Encased, size / 2, y, 1, size / 2, y, size - 2);
    }

    internal static void BuildStairs(PieceCanvas canvas, int size, int y, int z, int steps)
    {
        for (int step = 0; step < steps; ++step)
        {
            int x = size - 3 - step;
            int stepY = y - step;
            canvas.Set(TowerBlocks.MakeStair(Direction.West), x, stepY, z);
            canvas.Set(TowerBlocks.Encased, x, stepY - 1, z);
            canvas.Clear(x, stepY + 1, z, x, stepY + 3, z);
            canvas.Clear(x - 1, stepY + 2, z, x - 1, stepY + 3, z);
        }
    }

    private static void BuildHalf(PieceCanvas canvas, int size, int y)
    {
        canvas.Fill(TowerBlocks.Towerwood, size / 2, y, 1, size - 2, y, size - 2);
        canvas.Fill(TowerBlocks.Encased, size / 2 - 1, y, 1, size / 2 - 1, y, size - 2);
    }
}
