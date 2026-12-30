using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal static class PalaceRooms
{
    private const int First = 3;
    private const int Second = 7;
    private const int Far = 9;
    private const int BeamLift = 5;

    internal static IReadOnlyList<PalaceFloorKind> Kinds { get; } = new PalaceFloorKind[]
    {
        new(1, FloorParts.Left | FloorParts.LeftBack, FloorParts.LeftBack | FloorParts.Left | FloorParts.LeftFront,
            BuildWallSteps),
        new(6, FloorParts.Left | FloorParts.Middle | FloorParts.Right | FloorParts.LeftFront | FloorParts.Front |
            FloorParts.RightFront | FloorParts.Pillars,
            FloorParts.Middle | FloorParts.Right | FloorParts.Pillars, PalaceClimbs.BuildParkour),
        new(6, FloorParts.LeftBack | FloorParts.Back | FloorParts.RightBack | FloorParts.Left | FloorParts.Middle |
            FloorParts.Right | FloorParts.Pillars,
            FloorParts.LeftBack | FloorParts.Back | FloorParts.Left | FloorParts.Middle | FloorParts.LeftFront |
            FloorParts.Front | FloorParts.Pillars, PalaceClimbs.BuildPlatforms),
        new(1, FloorParts.RightBack | FloorParts.Right | FloorParts.RightFront,
            FloorParts.LeftBack | FloorParts.RightBack | FloorParts.Left | FloorParts.LeftFront | FloorParts.Pillars,
            PalaceClimbs.BuildStairway),
        new(1, FloorParts.LeftBack | FloorParts.Left, FloorParts.RightBack | FloorParts.Back | FloorParts.Pillars,
            BuildDeck),
        new(1, FloorParts.Left | FloorParts.LeftFront, FloorParts.Back | FloorParts.RightBack | FloorParts.Pillars,
            BuildInnerSteps),
        new(1, FloorParts.LeftBack | FloorParts.Left, FloorParts.RightFront, BuildRoundSteps),
        new(1, FloorParts.Left | FloorParts.LeftBack,
            FloorParts.LeftBack | FloorParts.LeftFront | FloorParts.RightFront | FloorParts.Pillars,
            BuildBeamedSteps)
    };

    internal static void BuildPillars(PieceCanvas canvas, int low, int high)
    {
        foreach (int x in new[] { First, Second })
        foreach (int z in new[] { First, Second })
            canvas.Fill(PalaceBlocks.Pillar, x, low, z, x, high, z);
    }

    internal static void BuildPillars(PalaceRoom room) => BuildPillars(room.Down, room.Bottom + 1, room.Top - 1);

    internal static void BuildBeams(PieceCanvas canvas, int y)
    {
        foreach (int side in new[] { First, Second })
        {
            canvas.Fill(PalaceBlocks.BeamZ, side, y, 1, side, y, Far);
            canvas.Fill(PalaceBlocks.BeamX, 1, y, side, Far, y, side);
        }
    }

    private static void BuildWallSteps(PalaceRoom room)
    {
        (PieceCanvas canvas, int bottom, int top) = (room.Up, room.Bottom, room.Top);
        for (int z = 1; z <= Far; ++z)
        {
            bool isEven = z % 2 == 0;
            int high = top - z / 2;
            int low = bottom + 1 + z / 2;
            canvas.Fill(PalaceBlocks.Pillar, Far, bottom + 1, z, Far, high - 1, z);
            canvas.Set(isEven ? PalaceBlocks.Pillar : PalaceBlocks.Slab, Far, high, z);
            canvas.Fill(PalaceBlocks.Pillar, Far - 1, bottom + 1, z, Far - 1, low - 1, z);
            canvas.Set(isEven ? PalaceBlocks.Slab : PalaceBlocks.Pillar, Far - 1, low, z);
        }

        canvas.Set(PalaceBlocks.Slab, Second, bottom + 1, 1);
        canvas.Clear(Far, top, 2, Far, top, 6);
        if (room.TryPlaceTreasure(canvas, Rotation.Counterclockwise90, 1, 8, 5))
            canvas.Set(PalaceBlocks.BeamX, 1, bottom + 7, 5);
    }

    private static void BuildRoundSteps(PalaceRoom room)
    {
        BuildWindingSteps(room);
        if (room.TryPlaceTreasure(room.Up, Rotation.Counterclockwise90, 1, 5, 5))
            room.Up.Set(PalaceBlocks.BeamX, 1, room.Bottom + 4, 5);
    }

    private static void BuildBeamedSteps(PalaceRoom room)
    {
        (PieceCanvas canvas, int bottom) = (room.Down, room.Bottom);
        BuildWindingSteps(room);
        BuildPillars(room);
        canvas.Fill(PalaceBlocks.BeamZ, First, bottom + 5, 1, First, bottom + 5, 2);
        canvas.Fill(PalaceBlocks.BeamZ, Second, bottom + 5, 1, Second, bottom + 5, 2);
        canvas.Fill(PalaceBlocks.BeamX, 8, bottom + 1, First, Far, bottom + 1, First);
        canvas.Fill(PalaceBlocks.BeamX, 8, bottom + 7, Second, Far, bottom + 7, Second);
        canvas.Fill(PalaceBlocks.BeamX, 1, bottom + 2, First, 2, bottom + 2, First);
        canvas.Fill(PalaceBlocks.BeamX, 1, bottom + 6, First, 2, bottom + 6, First);
        canvas.Fill(PalaceBlocks.BeamX, 1, bottom + 4, Second, 2, bottom + 4, Second);
        canvas.Fill(PalaceBlocks.BeamX, 1, bottom + 8, Second, 2, bottom + 8, Second);
        canvas.Fill(PalaceBlocks.BeamZ, First, bottom + 6, 8, First, bottom + 6, Far);
        canvas.Fill(PalaceBlocks.BeamZ, Second, bottom + 8, 8, Second, bottom + 8, Far);
        room.TryPlaceTreasure(room.Up, Rotation.Clockwise90, Second, 7, 1);
    }

    private static void BuildDeck(PalaceRoom room)
    {
        (PieceCanvas up, PieceCanvas down, int bottom, int top) = (room.Up, room.Down, room.Bottom, room.Top);
        BuildPillars(room);
        down.Fill(PalaceBlocks.Planks, First, bottom + BeamLift, First, Second, bottom + BeamLift, Second);
        for (int z = 6; z <= Far; ++z)
            down.Set(PalaceBlocks.PickSlab(z % 2 == 1), 1, bottom - 2 + z / 2, z);
        for (int x = 2; x < 6; ++x)
            down.Set(PalaceBlocks.PickSlab(x % 2 == 1), x, bottom + 2 + x / 2, Far);
        down.Set(PalaceBlocks.Slab, 5, bottom + 5, 8);
        up.Set(PalaceBlocks.Slab, 5, bottom + 6, 2);
        for (int x = 5; x <= Far; ++x)
            up.Set(PalaceBlocks.PickSlab(x % 2 == 1), x, bottom + 4 + x / 2, 1);
        up.Clear(Second, top, 1, Far, top, 1);
        up.Clear(Far, top, 2, Far, top, 4);
        for (int z = 2; z < 5; ++z)
            up.Set(PalaceBlocks.PickSlab(z % 2 == 1), Far, bottom + 8 + z / 2, z);
        room.TryPlaceTreasure(down, Rotation.Clockwise90, 5, 6, 5);
    }

    private static void BuildInnerSteps(PalaceRoom room)
    {
        (PieceCanvas canvas, int bottom, int top) = (room.Down, room.Bottom, room.Top);
        BuildPillars(room);
        for (int z = 6; z < 9; ++z)
            canvas.Set(PalaceBlocks.PickSlab(z % 2 == 1), 2, bottom - 2 + z / 2, z);
        for (int x = 3; x < 9; ++x)
            canvas.Set(PalaceBlocks.PickSlab(x % 2 == 1), x, bottom + 1 + x / 2, 8);
        canvas.Clear(8, top, 2, 8, top, 3);
        canvas.Clear(4, top, 2, Second, top, 2);
        for (int z = 7; z > 1; --z)
            canvas.Set(PalaceBlocks.PickSlab(z % 2 == 1), 8, top - 2 - (z - 1) / 2, z);
        for (int x = 7; x > 3; --x)
            canvas.Set(PalaceBlocks.PickSlab(x % 2 == 1), x, top + 1 - (x - 1) / 2, 2);
        if (room.TryPlaceTreasure(room.Up, Rotation.Clockwise90, First, 7, 5))
            room.Up.Fill(room.CrossBeam, First, bottom + 6, 4, First, bottom + 6, 6);
    }

    private static void BuildWindingSteps(PalaceRoom room)
    {
        (PieceCanvas canvas, int bottom, int top) = (room.Up, room.Bottom, room.Top);
        for (int z = 1; z <= Far; ++z)
            canvas.Set(PalaceBlocks.PickSlab(z % 2 == 0), Far, top - z / 2, z);
        for (int x = 1; x < Far; ++x)
            canvas.Set(PalaceBlocks.PickSlab(x % 2 == 0), x, bottom + 2 + (x - 1) / 2, Far);
        canvas.Set(PalaceBlocks.TopSlab, 1, bottom + 1, 8);
        canvas.Set(PalaceBlocks.Slab, 1, bottom + 1, Second);
        canvas.Clear(Far, top, 2, Far, top, 6);
    }
}
