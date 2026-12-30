using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class TowerFurniture
{
    private const int CageSize = 3;
    private const int PostGap = 3;
    private const int LowestSmallJungleTree = 3;
    private const int SmallJungleRange = 3;

    internal static void BuildCage(PieceCanvas canvas, int x, int y, int z) =>
        BuildFrame(canvas, x, y, z, CageSize, CageSize, CageSize, true);

    internal static void BuildFrame(PieceCanvas canvas, int x, int y, int z, int width, int height, int length,
        bool isFenced)
    {
        for (int stepX = 0; stepX < width; ++stepX)
        for (int stepZ = 0; stepZ < length; ++stepZ)
        {
            bool isPost = IsPost(stepX, width) && IsPost(stepZ, length);
            Direction side = stepX == 0 ? Direction.West :
                stepX == width - 1 ? Direction.East :
                stepZ == 0 ? Direction.North :
                stepZ == length - 1 ? Direction.South : null;
            if (isPost)
                BuildPost(canvas, x + stepX, y, z + stepZ, height);
            else if (side != null)
                BuildSide(canvas, side, x + stepX, y, z + stepZ, height, isFenced);
        }
    }

    internal static void BuildPost(PieceCanvas canvas, int x, int y, int z, int height = 4) =>
        canvas.Fill(TowerBlocks.Encased, x, y + 1, z, x, y + height, z);

    internal static void BuildDais(PieceCanvas canvas, int y)
    {
        canvas.Fill(TowerBlocks.Encased, 17, y + 1, 1, 17, y + 4, 6);
        canvas.Fill(TowerBlocks.Encased, 12, y + 1, 1, 17, y + 4, 1);
        canvas.Fill(TowerBlocks.Towerwood, 13, y + 1, 2, 16, y + 1, 5);
        canvas.Fill(TowerBlocks.MakeStair(Direction.West), 12, y + 1, 2, 12, y + 1, 6);
        canvas.Fill(TowerBlocks.MakeStair(Direction.South), 12, y + 1, 6, 16, y + 1, 6);
    }

    internal static void BuildNiche(PieceCanvas canvas, BlockState filling, int x, int y, int z, Direction side)
    {
        canvas.Set(TowerBlocks.MakeStair(side, true), x, y + 2, z);
        canvas.Set(filling, x, y + 3, z);
        canvas.Set(TowerBlocks.MakeStair(side), x, y + 4, z);
    }

    internal static void BuildFirePit(PieceCanvas canvas, int x, int y, int z)
    {
        BuildPlinth(canvas, GameBlocks.Netherrack.DefaultBlockState, x, y, z);
        canvas.Set(GameBlocks.Fire.DefaultBlockState, x, y + 1, z);
    }

    internal static void BuildPlanter(PieceCanvas canvas, Random random, int x, int y, int z)
    {
        int kind = random.NextInt(PlanterTrees.Kinds);
        BuildPlinth(canvas, GameBlocks.Dirt.DefaultBlockState, x, y, z);
        BlockPos trunk = canvas.Find(x, y + 1, z);
        if (canvas.Clip.IsInside(trunk))
            PlanterTrees.Grow(canvas.Level, canvas.Random, trunk, kind, LowestSmallJungleTree +
                canvas.Random.NextInt(SmallJungleRange) + canvas.Random.NextInt(SmallJungleRange));
    }

    private static void BuildPlinth(PieceCanvas canvas, BlockState middle, int x, int y, int z)
    {
        canvas.Fill(TowerBlocks.Encased, x - 1, y, z - 1, x + 1, y, z + 1);
        canvas.Set(TowerBlocks.MakeStair(Direction.West), x - 1, y, z);
        canvas.Set(TowerBlocks.MakeStair(Direction.East), x + 1, y, z);
        canvas.Set(TowerBlocks.MakeStair(Direction.South), x, y, z + 1);
        canvas.Set(TowerBlocks.MakeStair(Direction.North), x, y, z - 1);
        canvas.Set(middle, x, y, z);
    }

    private static bool IsPost(int step, int length) => step % PostGap == 0 || step == length - 1;

    private static void BuildSide(PieceCanvas canvas, Direction side, int x, int y, int z, int height, bool isFenced)
    {
        canvas.Set(TowerBlocks.MakeStair(side), x, y + 1, z);
        canvas.Set(TowerBlocks.MakeStair(side, true), x, y + height, z);
        if (isFenced)
            canvas.Fill(TowerBlocks.Fence, x, y + 2, z, x, y + height - 1, z);
    }
}
