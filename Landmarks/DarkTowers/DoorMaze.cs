using ArcTwilightForest.Landmarks.Mazes;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class DoorMaze
{
    private const int Cells = 6;
    private const float DoorChance = 0.3f;
    private const int StartCell = 5;

    private static readonly MazeLook s_look = new()
    {
        CorridorWidth = 2, Tall = 3, HeadHeight = 1, Wall = _ => TowerBlocks.Towerwood, Head = TowerBlocks.Encased,
        Pillar = TowerBlocks.Encased, Door = TowerBlocks.Reappearing
    };

    internal static void Build(PieceCanvas canvas, Random random, int y)
    {
        MazeGrid grid = MakeGrid(random);
        new MazeBuilder(canvas, grid, s_look, 0, y + 1, 0).Build();
        for (int x = 0; x < Cells; ++x)
        for (int z = 0; z < Cells; ++z)
            BuildDeadEnd(canvas, grid, x, y, z);
    }

    private static MazeGrid MakeGrid(Random random)
    {
        var grid = new MazeGrid(Cells);
        int last = grid.Width - 1;
        grid.Open(0, 0, last, 0);
        grid.Open(0, last, last, last);
        grid.Open(0, 0, 0, last);
        grid.Open(last, 0, last, last);
        grid.Open(1, 1, 5, 5);
        grid.Open(1, 6, 1, 9);
        grid.Open(6, 1, 7, 1);
        grid.SetDoor(1, 10);
        grid.SetDoor(8, 1);
        grid.CarvePassages(random, DoorChance, 0, StartCell);
        return grid;
    }

    private static void BuildDeadEnd(PieceCanvas canvas, MazeGrid grid, int cellX, int y, int cellZ)
    {
        Direction way = FindOnlyWay(grid, cellX, cellZ);
        if (way == null)
            return;
        int x = cellX * 3 + 1;
        int z = cellZ * 3 + 1;
        int backX = way.StepX < 0 ? 1 : 0;
        int backZ = way.StepZ < 0 ? 1 : 0;
        (int X, int Z) left = way.StepX != 0 ? (x + backX, z + backX) : (x + 1 - backZ, z + backZ);
        (int X, int Z) right = way.StepX != 0 ? (x + backX, z + 1 - backX) : (x + backZ, z + backZ);
        canvas.Set(TowerBlocks.Encased, left.X, y + 1, left.Z);
        canvas.Set(TowerBlocks.Encased, right.X, y + 1, right.Z);
        canvas.SetDoubleChest(GameBlocks.Chest, TowerTreasure.Loot, TowerTreasure.Loot, way.GetOpposite(), y + 2,
            left, right);
    }

    private static Direction FindOnlyWay(MazeGrid grid, int x, int z)
    {
        Direction way = null;
        for (int side = 0; side < 4; ++side)
        {
            Direction direction = Direction.From2DDataValue(side);
            if (grid.HasWall(x, z, direction.StepX, direction.StepZ))
                continue;
            if (way != null)
                return null;
            way = direction;
        }

        return way;
    }
}
