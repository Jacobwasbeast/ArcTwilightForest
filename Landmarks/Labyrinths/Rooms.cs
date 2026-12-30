using System;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal static class Rooms
{
    internal const string Loot = "labyrinth_room";
    internal const int Inside = 14;

    private const string VaultLoot = "labyrinth_vault";
    private const string JackpotLoot = "labyrinth_vault_jackpot";
    private const double Middle = 7.5;

    internal static int MeasureCrowding(int x, int z)
    {
        double alongX = Middle - x;
        double alongZ = Middle - z;
        return (int)Math.Floor(7.0 / Math.Sqrt(alongX * alongX + alongZ * alongZ) + 0.5);
    }

    internal static void BuildExit(PieceCanvas canvas)
    {
        canvas.Fill(LabyrinthBlocks.Brick, 5, -5, 5, 10, 0, 10);
        canvas.Fill(LabyrinthBlocks.Decorative, 5, 1, 5, 10, 4, 10);
        canvas.Fill(LabyrinthBlocks.Bars, 5, 2, 5, 10, 3, 10);
        canvas.Clear(6, -5, 6, 9, 4, 9);
    }

    internal static void BuildCollapse(PieceCanvas canvas)
    {
        Random random = canvas.Random;
        for (int x = 1; x < Inside; ++x)
        for (int z = 1; z < Inside; ++z)
        {
            int crowding = MeasureCrowding(x, z);
            int gravel = random.NextInt(crowding);
            int root = random.NextInt(crowding);
            if (gravel > 0)
            {
                canvas.Fill(GameBlocks.Gravel.DefaultBlockState, x, 1, z, x, gravel + 1, z);
                canvas.Clear(x, gravel + 1, z, x, gravel + 6, z);
            }
            else if (root > 0)
            {
                canvas.Cover(GameBlocks.Dirt.DefaultBlockState, x, 5, z, x, 5 + root, z);
                canvas.Fill(LabyrinthBlocks.RootStrand, x, 5 - random.NextInt(5), z, x, 5, z);
            }
            else if (random.NextInt(crowding + 1) > 0)
                canvas.Clear(x, 5, z, x, 5, z);
        }
    }

    internal static void BuildFountain(PieceCanvas canvas)
    {
        canvas.Fill(LabyrinthBlocks.Decorative, 5, 1, 5, 10, 1, 10);
        canvas.Fill(GameBlocks.Water.DefaultBlockState, 6, 1, 6, 9, 1, 9);
    }

    internal static void BuildVault(PieceCanvas canvas)
    {
        canvas.Fill(LabyrinthBlocks.Decorative, 0, 1, 0, 15, 4, 15);
        canvas.Fill(LabyrinthBlocks.Brick, 0, 2, 0, 15, 3, 15);
        canvas.Clear(6, 2, 6, 9, 3, 9);
        var sides = new[] { (6, 5, 9, 5), (6, 10, 9, 10), (5, 6, 5, 9), (10, 6, 10, 9) };
        foreach ((int x0, int z0, int x1, int z1) in sides)
        {
            canvas.Fill(GameBlocks.OakPressurePlate.DefaultBlockState, x0, 2, z0, x1, 2, z1);
            canvas.Fill(GameBlocks.Sand.DefaultBlockState, x0, 4, z0, x1, 4, z1);
            canvas.Fill(LabyrinthBlocks.Tnt, x0, 0, z0, x1, 0, z1);
        }

        BlockPos corner = canvas.Find(0, 0, 0);
        int jackpot = new Random(corner.X * 31L + corner.Z).NextInt(4);
        SetVaultChest(canvas, Direction.South, (7, 6), (8, 6), jackpot == 0);
        SetVaultChest(canvas, Direction.North, (8, 9), (7, 9), jackpot == 1);
        SetVaultChest(canvas, Direction.East, (6, 8), (6, 7), jackpot == 2);
        SetVaultChest(canvas, Direction.West, (9, 7), (9, 8), jackpot == 3);
    }

    internal static void BuildGuards(PieceCanvas canvas)
    {
        BuildCage(canvas, 3, 3);
        BuildCage(canvas, 10, 3);
        BuildCage(canvas, 3, 10);
        BuildCage(canvas, 10, 10);
        canvas.SetSpawner(TwilightMonsters.Minotaur.GameType, 4, 2, 4);
        canvas.SetChest(Loot, 4, 2, 11);
        canvas.SetChest(Loot, 11, 2, 4);
        canvas.Set(GameBlocks.OakPressurePlate.DefaultBlockState, 11, 1, 11);
        canvas.Set(LabyrinthBlocks.Tnt, 10, 0, 11);
        canvas.Set(LabyrinthBlocks.Tnt, 11, 0, 10);
        canvas.Set(LabyrinthBlocks.Tnt, 11, 0, 12);
        canvas.Set(LabyrinthBlocks.Tnt, 12, 0, 11);
    }

    private static void BuildCage(PieceCanvas canvas, int x, int z)
    {
        canvas.Fill(LabyrinthBlocks.Cut, x, 1, z, x, 4, z);
        canvas.Fill(LabyrinthBlocks.Cut, x + 2, 1, z, x + 2, 4, z);
        canvas.Fill(LabyrinthBlocks.Cut, x, 1, z + 2, x, 4, z + 2);
        canvas.Fill(LabyrinthBlocks.Cut, x + 2, 1, z + 2, x + 2, 4, z + 2);
        canvas.Set(GameBlocks.OakPlanks.DefaultBlockState, x + 1, 1, z + 1);
        canvas.Set(GameBlocks.OakPlanks.DefaultBlockState, x + 1, 4, z + 1);
        for (int side = 0; side < 4; ++side)
        {
            Direction facing = Direction.From2DDataValue(side);
            int sideX = x + 1 + facing.StepX;
            int sideZ = z + 1 + facing.StepZ;
            canvas.Set(LabyrinthBlocks.MakeStair(facing), sideX, 1, sideZ);
            canvas.Fill(LabyrinthBlocks.Bars, sideX, 2, sideZ, sideX, 3, sideZ);
            canvas.Set(LabyrinthBlocks.MakeStair(facing, true), sideX, 4, sideZ);
        }
    }

    private static void SetVaultChest(PieceCanvas canvas, Direction facing, (int X, int Z) left, (int X, int Z) right,
        bool isJackpot)
    {
        canvas.SetDoubleChest(GameBlocks.Chest, isJackpot ? JackpotLoot : VaultLoot, VaultLoot, facing, 2, left, right);
    }
}
