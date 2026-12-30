using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal sealed class PalaceFloors
{
    private const int FloorHeight = 10;
    private const int Last = PalaceTower.Width - 1;
    private const int TurnBits = 2;
    private const int RingBits = 8;
    private const int Ring = (1 << RingBits) - 1;
    private const int MostTries = 1000;
    private const int FirstBand = 4;
    private const int SecondBand = 7;
    private const string TopLoot = "aurora_room";

    private static readonly FloorParts[,] s_bands =
    {
        { FloorParts.LeftBack, FloorParts.Left, FloorParts.LeftFront },
        { FloorParts.Back, FloorParts.Middle, FloorParts.Front },
        { FloorParts.RightBack, FloorParts.Right, FloorParts.RightFront }
    };

    private readonly bool _hasCrossBeams;
    private readonly PalaceFloor[] _floors;

    internal PalaceFloors(Random random, int count, IReadOnlyList<BlockPos> doors)
    {
        _hasCrossBeams = !random.NextBoolean();
        _floors = Plan(random, count - 1, doors);
    }

    internal void Build(PieceCanvas canvas, Direction facing, int treasureFloor, bool isDeadEnd)
    {
        for (int i = 0; i < _floors.Length; ++i)
        {
            int bottom = i * FloorHeight;
            int top = bottom + FloorHeight;
            canvas.Fill(PalaceBlocks.Planks, 1, top, 1, Last - 1, top, Last - 1);
        }

        BuildTop(canvas, _floors.Length * FloorHeight, isDeadEnd);
        for (int i = _floors.Length - 1; i >= 0; --i)
        {
            (PalaceFloorKind kind, int turns) = _floors[i];
            int bottom = i * FloorHeight;
            kind.Build(new PalaceRoom(canvas, facing, FindTurn(turns), bottom, bottom + FloorHeight,
                i == treasureFloor));
        }
    }

    private void BuildTop(PieceCanvas canvas, int bottom, bool isDeadEnd)
    {
        const int beam = 5;
        const int middle = Last / 2;
        PalaceRooms.BuildBeams(canvas, bottom + beam);
        if (!_hasCrossBeams)
            canvas.Clear(3, bottom + beam, 3, 7, bottom + beam, 7);
        PalaceRooms.BuildPillars(canvas, bottom + 1, bottom + FloorHeight - 1);
        if (!isDeadEnd)
            return;
        PieceCanvas turned = canvas.Turn(FindTurn(0));
        turned.Fill(PalaceBlocks.Pillar, middle, bottom + 1, middle, middle, bottom + beam - 1, middle);
        turned.SetChest(TopLoot, middle, bottom + beam, middle);
    }

    private static Rotation FindTurn(int turns) =>
        Rotation.Counterclockwise90.GetRotated(Rotation.Values[turns]);

    private static PalaceFloor[] Plan(Random random, int count, IReadOnlyList<BlockPos> doors)
    {
        var floors = new PalaceFloor[count];
        var shut = new FloorParts[count + 1];
        foreach (BlockPos door in doors)
        {
            int floor = door.Y / FloorHeight;
            shut[floor] |= FindPart(door);
        }

        for (int tries = 0; tries < MostTries; ++tries)
        {
            if (TryPlan(random, floors, shut))
                return floors;
        }

        Array.Clear(shut, 0, shut.Length);
        TryPlan(random, floors, shut);
        return floors;
    }

    private static bool TryPlan(Random random, PalaceFloor[] floors, FloorParts[] shut)
    {
        FloorParts above = FloorParts.Middle | FloorParts.Pillars;
        for (int i = floors.Length - 1; i >= 0; --i)
        {
            if (!TryPick(random, above | shut[i + 1], shut[i], out PalaceFloor floor))
                return false;
            floors[i] = floor;
            above = Turn(floor.Kind.Exit, floor.Turns);
        }

        return true;
    }

    private static bool TryPick(Random random, FloorParts above, FloorParts below, out PalaceFloor floor)
    {
        int total = 0;
        foreach (PalaceFloorKind kind in PalaceRooms.Kinds)
            total += CountTurns(kind, above, below) > 0 ? kind.Weight : 0;
        floor = default;
        if (total == 0)
            return false;
        int pick = random.NextInt(total);
        foreach (PalaceFloorKind kind in PalaceRooms.Kinds)
        {
            int ways = CountTurns(kind, above, below);
            if (ways == 0 || (pick -= kind.Weight) >= 0)
                continue;
            floor = new PalaceFloor(kind, FindFit(kind, above, below, random.NextInt(ways)));
            return true;
        }

        return false;
    }

    private static int CountTurns(PalaceFloorKind kind, FloorParts above, FloorParts below)
    {
        int count = 0;
        for (int turns = 0; turns < Rotation.Values.Length; ++turns)
            count += Fits(kind, turns, above, below) ? 1 : 0;
        return count;
    }

    private static int FindFit(PalaceFloorKind kind, FloorParts above, FloorParts below, int index)
    {
        for (int turns = 0; turns < Rotation.Values.Length; ++turns)
        {
            if (Fits(kind, turns, above, below) && index-- == 0)
                return turns;
        }

        return 0;
    }

    private static bool Fits(PalaceFloorKind kind, int turns, FloorParts above, FloorParts below) =>
        (Turn(kind.Entry, turns) & above) == 0 && (Turn(kind.Exit, turns) & below) == 0;

    private static FloorParts Turn(FloorParts parts, int turns)
    {
        int ring = (int)parts & Ring;
        int shift = turns * TurnBits;
        ring = (ring << shift | ring >> RingBits - shift) & Ring;
        return (FloorParts)(ring | (int)parts & ~Ring);
    }

    private static FloorParts FindPart(BlockPos door) => s_bands[FindBand(door.Z), FindBand(door.X)];

    private static int FindBand(int along) => along < FirstBand ? 0 : along < SecondBand ? 1 : 2;
}
