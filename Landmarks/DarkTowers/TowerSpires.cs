using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class TowerSpires
{
    private const int Tip = 10;

    internal static void BuildAntenna(PieceCanvas canvas, int size)
    {
        int middle = size / 2;
        canvas.Fill(TowerBlocks.Encased, middle, 1, middle, middle, 9, middle);
        BuildCross(canvas, middle, 1, middle);
        canvas.Fill(TowerBlocks.Encased, middle - 1, 8, middle - 1, middle + 1, 8, middle + 1);
        BuildCross(canvas, middle, 7, middle);
        BuildCross(canvas, middle, 9, middle);
    }

    internal static void BuildCactus(PieceCanvas canvas, int size)
    {
        int middle = size / 2;
        BuildTrunk(canvas, middle);
        foreach (Rotation turn in Rotation.Values)
            BuildArm(canvas.Turn(turn), middle, turn);
    }

    internal static void BuildRings(PieceCanvas canvas, int size)
    {
        int middle = size / 2;
        BuildRailing(canvas, size);
        BuildTrunk(canvas, middle);
        BuildRing(canvas, 6, middle);
        BuildRing(canvas, 8, middle);
    }

    internal static void BuildPosts(PieceCanvas canvas, int size)
    {
        BuildRailing(canvas, size);
        BuildSmallAntenna(canvas, 4, size - 2, size - 2);
        BuildSmallAntenna(canvas, 5, 1, size - 2);
        BuildSmallAntenna(canvas, 6, size - 2, 1);
        BuildSmallAntenna(canvas, 7, 1, 1);
    }

    private static void BuildRailing(PieceCanvas canvas, int size)
    {
        int last = size - 1;
        foreach (Rotation turn in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(turn);
            side.Fill(TowerBlocks.Fence, 1, 1, 0, last - 1, 1, 0);
            side.Set(TowerBlocks.Encased, 0, 1, 0);
        }
    }

    private static void BuildTrunk(PieceCanvas canvas, int middle)
    {
        canvas.Fill(TowerBlocks.Towerwood, middle, 1, middle, middle, Tip - 1, middle);
        canvas.Set(TowerBlocks.Encased, middle, Tip, middle);
        BuildCross(canvas, middle, 1, middle);
    }

    private static void BuildArm(PieceCanvas canvas, int middle, Rotation turn)
    {
        int y = turn == Rotation.None ? 7 : turn == Rotation.Clockwise90 ? 6 : turn == Rotation.Clockwise180 ? 5 : 4;
        canvas.Fill(TowerBlocks.Encased, middle + 1, y, middle, middle + 2, y, middle);
        canvas.Fill(TowerBlocks.Encased, middle + 2, y + 1, middle, middle + 2, y + 2, middle);
        canvas.Set(TowerBlocks.Encased, middle + 3, y + 2, middle);
    }

    private static void BuildRing(PieceCanvas canvas, int y, int middle)
    {
        foreach (Rotation turn in Rotation.Values)
            canvas.Turn(turn).Fill(TowerBlocks.Encased, middle - 1, y, middle - 2, middle + 1, y, middle - 2);
    }

    private static void BuildSmallAntenna(PieceCanvas canvas, int height, int x, int z)
    {
        canvas.Fill(TowerBlocks.Towerwood, x, 1, z, x, height - 1, z);
        canvas.Fill(TowerBlocks.Encased, x, height, z, x, height + 2, z);
        BuildCross(canvas, x, height + 1, z);
    }

    private static void BuildCross(PieceCanvas canvas, int x, int y, int z)
    {
        canvas.Fill(TowerBlocks.Encased, x - 1, y, z, x + 1, y, z);
        canvas.Fill(TowerBlocks.Encased, x, y, z - 1, x, y, z + 1);
    }
}
