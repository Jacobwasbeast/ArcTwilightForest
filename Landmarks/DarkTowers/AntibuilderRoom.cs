using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class AntibuilderRoom
{
    private const int First = 9;
    private const int Last = 17;
    private const int Front = 3;
    private const int Solid = 11;
    private const int Airy = 12;

    internal static void Build(PieceCanvas canvas, Random random, int y)
    {
        for (int x = First; x <= Last; ++x)
        for (int z = Front; z <= Last; ++z)
        {
            bool isOddX = (x & 1) == 1;
            bool isOddZ = (z & 1) == 1;
            if (isOddX && isOddZ)
                canvas.Fill(TowerBlocks.Encased, x, y + 1, z, x, y + 4, z);
            else if (isOddX || isOddZ)
                BuildFence(canvas, random, x, y, z);
        }

        canvas.Set(TowerBlocks.Antibuilder, 15, y + 2, 7);
        canvas.Set(TowerBlocks.Antibuilder, 11, y + 3, 7);
        canvas.Set(TowerBlocks.Antibuilder, 15, y + 2, 13);
        canvas.Set(TowerBlocks.Antibuilder, 11, y + 3, 13);
        canvas.Set(TowerBlocks.Antibuilder, 5, y + 3, 13);
    }

    private static void BuildFence(PieceCanvas canvas, Random random, int x, int y, int z)
    {
        canvas.Fill(TowerBlocks.Fence, x, y + 1, z, x, y + 4, z);
        if (x == Solid)
            return;
        canvas.Set(TowerBlocks.Air, x, y + 1 + random.NextInt(4), z);
        if (x > Airy)
            canvas.Set(TowerBlocks.Air, x, y + 1 + random.NextInt(3), z);
    }
}
