using System;
using ArcTwilightForest.Mobs.Monsters.Tower;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class TimberMaze
{
    private const int GhastlingRange = 16;
    private const int GhastlingLimit = 2;
    private const int LampRange = 15;

    private static readonly int[] s_beams = { 4, 9, 14 };
    private static readonly int[] s_spawnerColumns = { 6, 7, 11 };
    private static readonly int[] s_spawnerRows = { 6, 11, 12 };
    private static readonly int[] s_lampColumns = { 2, 12, 16 };

    private static BlockState Log => TwilightWoods.TwilightOak.Log.DefaultBlockState;

    internal static void Build(PieceCanvas canvas, Random random, int size, int bottom, int top, Rotation exit)
    {
        Rotation turn = Rotation.None;
        for (int y = bottom; y < top; y += TowerFloors.Spacing)
        {
            turn = turn.GetRotated(Rotation.Clockwise90);
            bool isLowest = y == bottom;
            bool isHighest = y >= top - TowerFloors.Spacing;
            PieceCanvas floor = canvas.Turn(turn);
            BuildBeams(floor, random, size, y, isLowest);
            if (isHighest)
                BuildExit(canvas.Turn(exit), y);
            else if (!isLowest)
                BuildSpawner(canvas, random, y);
            int lampX = Pick(random, s_lampColumns);
            int lampZ = 2 + random.NextInt(LampRange);
            floor.Set(TowerBlocks.Lamp, lampX, y + 2, lampZ);
            floor.Set(Fittings.MakeLever(random.NextBoolean() ? LeverDirection.DownX : LeverDirection.DownZ), lampX,
                y + 1, lampZ);
        }
    }

    private static void BuildBeams(PieceCanvas canvas, Random random, int size, int y, bool isLowest)
    {
        BlockState beam = Timbers.Lay(Log, Direction.South);
        BlockState crossbeam = Timbers.Lay(Log, Direction.East);
        foreach (int x in s_beams)
            canvas.Fill(beam, x, y, 1, x, y, size - 2);
        for (int gap = 0; gap < s_beams.Length - 1; ++gap)
        {
            int z = PickBetweenBeams(random, size);
            canvas.Fill(crossbeam, s_beams[gap] + 1, y, z, s_beams[gap + 1] - 1, y, z);
        }

        foreach (int x in s_beams)
        {
            int z = Pick(random, s_beams);
            if (!isLowest || HasFooting(canvas, x, y - TowerFloors.Spacing, z))
                BuildPost(canvas, x, y, z);
        }
    }

    private static void BuildPost(PieceCanvas canvas, int x, int y, int z)
    {
        Direction ladder = x == s_beams[0] ? Direction.West : x == s_beams[2] ? Direction.East : null;
        if (ladder == null)
            Timbers.BuildPost(canvas, Log, x, y, z, TowerFloors.Spacing);
        else
            Timbers.BuildLadder(canvas, Log, x, y, z, ladder, TowerFloors.Spacing);
    }

    private static bool HasFooting(PieceCanvas canvas, int x, int y, int z)
    {
        BlockState state = canvas.Get(x, y, z);
        return state.GetMaterial() != Material.Air && state != TowerBlocks.Encased;
    }

    private static void BuildExit(PieceCanvas canvas, int y)
    {
        Timbers.BuildPost(canvas, Log, 4, y + TowerFloors.Spacing, 9, TowerFloors.Spacing);
        canvas.Fill(Fittings.MakeLadder(Direction.North), 4, y + 1, 10, 4, y + 4, 10);
        canvas.Set(TowerBlocks.Air, 4, y + 6, 9);
        canvas.Fill(TowerBlocks.Fence, 5, y + 5, 10, 5, y + 6, 10);
        canvas.Fill(TowerBlocks.Fence, 3, y + 5, 10, 3, y + 6, 10);
    }

    private static void BuildSpawner(PieceCanvas canvas, Random random, int y)
    {
        BaseMobSpawner spawner = canvas.SetSpawner(TowerMonsters.Ghastling.GameType, Pick(random, s_spawnerColumns),
            y + 2, Pick(random, s_spawnerRows));
        if (spawner == null)
            return;
        spawner.SpawnRange = GhastlingRange;
        spawner.MaxNearbyEntities = GhastlingLimit;
        spawner.SpawnCount = 1;
    }

    private static int PickBetweenBeams(Random random, int size)
    {
        while (true)
        {
            int z = 3 + random.NextInt(size - 6);
            if (Array.IndexOf(s_beams, z) < 0)
                return z;
        }
    }

    private static int Pick(Random random, int[] choices) => choices[random.NextInt(choices.Length)];
}
