using System;
using ArcTwilightForest.Trees;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal static class StrongholdWalls
{
    private const int RubbleRarity = 3;

    private static readonly Tag<Block> s_stones = TagRegistry.Block(new Identifier("minecraft:base_stone_overworld"));

    internal static void Build(PieceCanvas canvas, int x1, int y1, int z1)
    {
        BoundingBox part = canvas.Reach;
        for (int y = 0; y <= y1; ++y)
        for (int x = Math.Max(0, part.X0); x <= Math.Min(x1, part.X1); ++x)
        for (int z = Math.Max(0, part.Z0); z <= Math.Min(z1, part.Z1); ++z)
        {
            bool isSlab = y == 0 || y == y1;
            bool isWall = isSlab || x == 0 || x == x1 || z == 0 || z == z1;
            BlockState old = canvas.Get(x, y, z);
            if (old.GetMaterial() == Material.Air)
            {
                if (isWall)
                    canvas.Set(GameBlocks.Cobblestone.DefaultBlockState, x, y, z);
            }
            else if (isSlab)
                canvas.Set(StrongholdBlocks.PickFloor(canvas.Random), x, y, z);
            else if (!isWall)
                canvas.Set(GameBlocks.Air.DefaultBlockState, x, y, z);
            else if (old.GetBlock() != GameBlocks.Dirt)
                canvas.Set(StrongholdBlocks.PickWall(canvas.Random), x, y, z);
        }
    }

    internal static void BuildRuins(PieceCanvas canvas, int x1, int y1, int z1)
    {
        BoundingBox part = canvas.Reach;
        for (int y = 0; y <= y1; ++y)
        for (int x = Math.Max(0, part.X0); x <= Math.Min(x1, part.X1); ++x)
        for (int z = Math.Max(0, part.Z0); z <= Math.Min(z1, part.Z1); ++z)
        {
            if (!IsBuiltOn(canvas, x, y, z))
                continue;
            bool isSlab = y == 0 || y == y1;
            bool isWall = isSlab || x == 0 || x == x1 || z == 0 || z == z1;
            canvas.Set(isSlab ? StrongholdBlocks.PickFloor(canvas.Random) :
                isWall ? StrongholdBlocks.PickWall(canvas.Random) : GameBlocks.Air.DefaultBlockState, x, y, z);
        }
    }

    internal static void OpenRuinDoor(PieceCanvas canvas, int x, int y, int z, bool isOnSide)
    {
        int reachX = isOnSide ? 0 : 1;
        int reachZ = isOnSide ? 1 : 0;
        canvas.Cover(StrongholdBlocks.Fence, x - reachX, y, z - reachZ, x + reachX, y + 1, z + reachZ);
        canvas.Clear(x, y, z, x, y + 1, z);
    }

    private static bool IsBuiltOn(PieceCanvas canvas, int x, int y, int z)
    {
        BlockState old = canvas.Get(x, y, z);
        if (old.GetMaterial() == Material.Air)
            return canvas.Random.NextInt(RubbleRarity) == 0 &&
                   StrongholdBlocks.IsMasonry(canvas.Get(x, y - 1, z).GetBlock());
        return s_stones.Contains(old.GetBlock()) || TreeSpace.IsSoil(old);
    }
}
