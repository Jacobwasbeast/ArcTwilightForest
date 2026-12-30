using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal static class StrongholdDecor
{
    internal const string CacheLoot = "stronghold_cache";

    private const int StatueHeight = 4;

    internal static void BuildWallStatue(PieceCanvas canvas, int x, int y, int z, Direction front)
    {
        BuildStatuePillar(canvas, x, y, z);
        BuildStatueSide(canvas, x, y, z, front.GetClockWise(), front);
        BuildStatueSide(canvas, x, y, z, front.GetCounterClockWise(), front);
        int frontX = x + front.StepX;
        int frontZ = z + front.StepZ;
        canvas.Set(StrongholdBlocks.MakeStair(front, true), frontX, y + 2, frontZ);
        canvas.Fill(StrongholdBlocks.Fence, frontX, y, frontZ, frontX, y + 1, frontZ);
    }

    internal static void BuildCornerStatue(PieceCanvas canvas, int x, int y, int z, Direction sideX, Direction sideZ)
    {
        BuildStatuePillar(canvas, x, y, z);
        BuildCornerSide(canvas, x, y, z, sideX);
        BuildCornerSide(canvas, x, y, z, sideZ);
        int cornerX = x + sideX.StepX;
        int cornerZ = z + sideZ.StepZ;
        canvas.Set(StrongholdBlocks.MakeStair(sideX, true), cornerX, y + 2, cornerZ);
        canvas.Fill(StrongholdBlocks.Fence, cornerX, y, cornerZ, cornerX, y + 1, cornerZ);
    }

    internal static void BuildCache(PieceCanvas canvas, int x, int z, bool isTrapped)
    {
        canvas.SetChest(CacheLoot, x, 1, z, canvas.Turn(Direction.South), isTrapped);
        if (isTrapped)
            canvas.Set(GameBlocks.Tnt.DefaultBlockState, x, 0, z);
        canvas.Fill(StrongholdBlocks.MakeStair(Direction.West), x - 1, 1, z - 1, x - 1, 1, z + 1);
        canvas.Fill(StrongholdBlocks.MakeStair(Direction.East), x + 1, 1, z - 1, x + 1, 1, z + 1);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.North), x, 1, z - 1);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.South), x, 1, z + 1);
        canvas.Set(StrongholdBlocks.MakeStair(Direction.North), x, 2, z);
    }

    internal static void AddBraces(PieceCanvas canvas, int x, int z, Direction side, params int[] ceilings)
    {
        int braceX = x + side.StepX;
        int braceZ = z + side.StepZ;
        canvas.Set(StrongholdBlocks.MakeStair(side), braceX, 1, braceZ);
        foreach (int ceiling in ceilings)
            canvas.Set(StrongholdBlocks.MakeStair(side, true), braceX, ceiling, braceZ);
    }

    internal static void BuildCorners(PieceCanvas canvas, int height)
    {
        foreach (Rotation turn in Rotation.Values)
        {
            PieceCanvas corner = canvas.Turn(turn);
            corner.Fill(StrongholdBlocks.PickWall, 1, 1, 1, 1, height, 2);
            corner.Fill(StrongholdBlocks.PickWall, 2, 1, 1, 2, height, 1);
        }
    }

    private static void BuildStatuePillar(PieceCanvas canvas, int x, int y, int z) =>
        canvas.Fill(StrongholdBlocks.Pillar, x, y, z, x, y + StatueHeight, z);

    private static void BuildCornerSide(PieceCanvas canvas, int x, int y, int z, Direction side)
    {
        int sideX = x + side.StepX;
        int sideZ = z + side.StepZ;
        canvas.Set(StrongholdBlocks.MakeStair(side), sideX, y, sideZ);
        canvas.Set(StrongholdBlocks.MakeStair(side, true), sideX, y + 2, sideZ);
        canvas.Set(StrongholdBlocks.MakeStair(side), sideX, y + 3, sideZ);
        canvas.Set(GameBlocks.OakFence.DefaultBlockState, sideX, y + StatueHeight, sideZ);
    }

    private static void BuildStatueSide(PieceCanvas canvas, int x, int y, int z, Direction side, Direction front)
    {
        BuildCornerSide(canvas, x, y, z, side);
        int shoulderX = x + side.StepX + front.StepX;
        int shoulderZ = z + side.StepZ + front.StepZ;
        canvas.Set(StrongholdBlocks.MakeStair(front, true), shoulderX, y + 2, shoulderZ);
        canvas.Set(StrongholdBlocks.MakeStair(front), shoulderX, y + 3, shoulderZ);
    }
}
