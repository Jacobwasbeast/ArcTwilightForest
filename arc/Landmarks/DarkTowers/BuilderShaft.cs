using System;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class BuilderShaft
{
    private const int Sway = 5;
    private const int LampReach = 4;
    private const int LampTrails = 5;
    private const int TrailLength = 10;

    internal static void Build(PieceCanvas canvas, Random random, int size, int bottom, int top, Rotation exit)
    {
        Rotation turn = Rotation.None;
        for (int y = bottom; y < top - TowerFloors.Spacing; y += TowerFloors.Spacing)
        {
            BuildLevel(canvas.Turn(turn), random, size, y);
            turn = turn.GetRotated(Rotation.Clockwise90).GetRotated(Rotation.Values[random.NextInt(3)]);
        }

        foreach (Rotation side in new[] { Rotation.Clockwise90, Rotation.Counterclockwise90 })
        {
            PieceCanvas edge = canvas.Turn(side);
            BuildPlatform(edge, random, bottom, 5, true);
            edge.Fill(Fittings.MakeLadder(Direction.West), 1, bottom - 4, 5, 1, bottom - 1, 5);
        }

        BuildExit(canvas.Turn(exit), random, top);
    }

    private static void BuildLevel(PieceCanvas canvas, Random random, int size, int y)
    {
        int z = size / 2 + random.NextInt(Sway) - random.NextInt(Sway);
        BuildPlatform(canvas, random, y, z, false);
        canvas.Fill(Fittings.MakeLadder(Direction.West), 1, y + 1, z, 1, y + 4, z);
        BuildPlatform(canvas, random, y + TowerFloors.Spacing, z, true);
        if ((y & 1) == 1)
        {
            int x = 5 + 4 * random.NextInt(3);
            int side = random.NextBoolean() ? 5 : 13;
            canvas.Set(TowerBlocks.Antibuilder, x, y + 2, x == 9 ? side : 9);
        }
        else
            BuildLamps(canvas, random, new BlockPos(random.NextBoolean() ? 5 : 13, y, random.NextBoolean() ? 5 : 13));
    }

    private static void BuildPlatform(PieceCanvas canvas, Random random, int y, int z, bool hasHole)
    {
        canvas.Fill(TowerBlocks.Encased, 2, y, z - 1, 2, y, z + 1);
        canvas.Set(TowerBlocks.Encased, 1, y, z - 1);
        canvas.Set(TowerBlocks.Encased, 1, y, z + 1);
        if (!hasHole)
            canvas.Set(TowerBlocks.Encased, 1, y, z);
        canvas.Set(TowerBlocks.Builder, 2, y, hasHole ? z + 1 : z - 1);
        canvas.Set(MakeFloorLever(random), 2, y + 1, z);
    }

    private static void BuildExit(PieceCanvas canvas, Random random, int top)
    {
        int bottom = top - TowerFloors.Spacing;
        canvas.Fill(TowerBlocks.Encased, 5, bottom, 9, 7, bottom, 11);
        canvas.Fill(TowerBlocks.Encased, 6, bottom, 9, 6, top, 9);
        canvas.Fill(Fittings.MakeLadder(Direction.North), 6, bottom + 1, 10, 6, top - 1, 10);
        canvas.Set(TowerBlocks.Air, 6, top + 1, 9);
        canvas.Fill(TowerBlocks.Fence, 5, top, 10, 5, top + 1, 10);
        canvas.Fill(TowerBlocks.Fence, 7, top, 10, 7, top + 1, 10);
        canvas.Set(TowerBlocks.Builder, 7, bottom, 10);
        canvas.Set(MakeFloorLever(random), 7, bottom + 1, 11);
    }

    private static void BuildLamps(PieceCanvas canvas, Random random, BlockPos middle)
    {
        for (int trail = 0; trail < LampTrails; ++trail)
        {
            BlockPos pos = middle;
            for (int step = 0; step < TrailLength && IsNear(pos, middle); ++step)
            {
                canvas.Set(TowerBlocks.Lamp, pos.X, pos.Y, pos.Z);
                pos = pos.Relative(PickStep(random));
            }
        }

        for (int trail = 0; trail < LampTrails; ++trail)
            BuildSwitch(canvas, new Random(random.NextLong()), middle);
    }

    private static void BuildSwitch(PieceCanvas canvas, Random random, BlockPos middle)
    {
        BlockPos pos = middle;
        for (int step = 0; step < TrailLength; ++step)
        {
            Direction way = PickStep(random);
            pos = pos.Relative(way);
            if (!IsNear(pos, middle))
                return;
            if (canvas.Get(pos.X, pos.Y, pos.Z).GetBlock() == GameBlocks.RedstoneLamp)
                continue;
            canvas.Set(Fittings.MakeLever(FindMount(way)), pos.X, pos.Y, pos.Z);
            return;
        }
    }

    private static LeverDirection FindMount(Direction way)
    {
        if (way == Direction.North)
            return LeverDirection.South;
        if (way == Direction.South)
            return LeverDirection.North;
        if (way == Direction.East)
            return LeverDirection.West;
        if (way == Direction.West)
            return LeverDirection.East;
        return way == Direction.UP ? LeverDirection.UpX : LeverDirection.DownZ;
    }

    private static Direction PickStep(Random random)
    {
        int pick = random.NextInt(8);
        return Direction.From3DDataValue(pick > 5 ? pick - 2 : pick);
    }

    private static bool IsNear(BlockPos pos, BlockPos middle) =>
        Math.Abs(pos.X - middle.X) <= LampReach && Math.Abs(pos.Y - middle.Y) <= LampReach &&
        Math.Abs(pos.Z - middle.Z) <= LampReach;

    private static BlockState MakeFloorLever(Random random) =>
        Fittings.MakeLever(random.NextBoolean() ? LeverDirection.UpX : LeverDirection.UpZ);
}
