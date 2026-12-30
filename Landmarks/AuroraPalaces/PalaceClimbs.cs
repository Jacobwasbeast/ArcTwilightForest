using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.AuroraPalaces;

internal static class PalaceClimbs
{
    private const int First = 3;
    private const int Second = 7;
    private const int Steps = 22;
    private const int FirstRun = 7;
    private const int LaterRun = 8;

    internal static void BuildPlatforms(PalaceRoom room)
    {
        (PieceCanvas canvas, int bottom, int top) = (room.Up, room.Bottom, room.Top);
        canvas.Clear(2, top, 2, 8, top, 4);
        canvas.Clear(2, top, 2, 4, top, 6);
        canvas.Set(PalaceBlocks.Slab, Second, top, First);
        canvas.Set(PalaceBlocks.Slab, First, top, First);
        for (int y = 1; bottom + y < top; ++y)
        {
            int x = (y + 1) % 4 < 2 ? First : Second;
            int z = y % 4 < 2 ? First : Second;
            canvas.Fill(PalaceBlocks.Planks, x - 1, bottom + y, z - 1, x + 1, bottom + y, z + 1);
        }

        PalaceRooms.BuildPillars(room);
        room.TryPlaceTreasure(canvas, Rotation.Counterclockwise90, First, 5, 2);
    }

    internal static void BuildStairway(PalaceRoom room)
    {
        int bottom = room.Bottom;
        foreach (PieceCanvas side in new[] { room.Up, room.Down, room.Back, room.Side })
        {
            side.Fill(PalaceBlocks.Planks, 1, bottom, 1, 6, bottom, 3);
            if (side != room.Side)
                side.Fill(PalaceBlocks.Slab, 1, bottom + 1, 1, 3, bottom + 1, 3);
        }

        BuildSpiral(room.Back, bottom, room.Top);
        PalaceRooms.BuildPillars(room);
        if (room.TryPlaceTreasure(room.Up, Rotation.Counterclockwise90, First, 5, 2))
            room.Up.Fill(room.CrossBeam, First, bottom + 4, 1, First, bottom + 4, 2);
    }

    internal static void BuildParkour(PalaceRoom room)
    {
        (PieceCanvas canvas, int bottom, int top) = (room.Down, room.Bottom, room.Top);
        PalaceRooms.BuildPillars(room);
        canvas.Set(PalaceBlocks.Pillar, 5, bottom + 1, 5);
        BuildBeamZ(canvas, 5, bottom + 2, 7, 9);
        BuildBeamX(canvas, 1, 2, bottom + 3, Second);
        BuildBeamZ(canvas, First, bottom + 3, 8, 9);
        BuildBeamX(canvas, 1, 2, bottom + 7, Second);
        BuildBeamZ(canvas, First, bottom + 7, 8, 9);
        canvas.Clear(First, bottom + 4, Second, First, bottom + 6, Second);
        BuildBeamX(canvas, 1, 2, bottom + 4, 5);
        BuildBeamZ(canvas, First, bottom + 5, 1, 2);
        BuildBeamX(canvas, 1, 2, bottom + 5, First);
        canvas.Clear(First, bottom + 6, First, First, bottom + 8, First);
        BuildBeamZ(canvas, 5, bottom + 6, 1, 2);
        canvas.Clear(Second, bottom + 8, First, Second, top, First);
        BuildBeamZ(canvas, Second, bottom + 7, 1, 2);
        BuildBeamX(canvas, 8, 9, bottom + 7, First);
        BuildBeamX(canvas, 8, 9, bottom + 8, 5);
        BuildBeamX(canvas, 8, 9, bottom + 9, Second);
        BuildBeamZ(canvas, Second, bottom + 9, 8, 9);
        room.Up.Clear(2, top, 6, 8, top, 8);
        room.TryPlaceTreasure(room.Up, Rotation.Clockwise180, 8, 8, Second);
    }

    private static void BuildSpiral(PieceCanvas canvas, int bottom, int top)
    {
        canvas.Clear(8, top, 1, 9, top + 2, 9);
        for (int step = 0; step < Steps; ++step)
        {
            int first = Math.Min(step, FirstRun);
            int second = Math.Min(step - first, LaterRun);
            int third = Math.Min(step - first - second, LaterRun);
            int y = top - step / 2 + (second > 0 ? 1 : 0) + (third > 0 ? 1 : 0);
            int x = 9 - second;
            int z = 8 - first + third;
            canvas.Fill(PalaceBlocks.PickSlab(step % 2 == 0), first < FirstRun ? x - 1 : x, y, z,
                third > 0 ? x + 1 : x, y, second is > 0 and < FirstRun ? z + 1 : z);
        }

        canvas.Fill(PalaceBlocks.Planks, 8, top, 8, 9, top, 9);
        canvas.Fill(PalaceBlocks.Planks, 8, top - 3, 1, 9, top - 3, 2);
        canvas.Fill(PalaceBlocks.Planks, 1, bottom + 4, 1, 2, bottom + 4, 2);
        canvas.Fill(PalaceBlocks.Planks, 1, bottom + 1, 7, 2, bottom + 1, 9);
    }

    private static void BuildBeamX(PieceCanvas canvas, int x0, int x1, int y, int z) =>
        canvas.Fill(PalaceBlocks.BeamX, x0, y, z, x1, y, z);

    private static void BuildBeamZ(PieceCanvas canvas, int x, int y, int z0, int z1) =>
        canvas.Fill(PalaceBlocks.BeamZ, x, y, z0, x, y, z1);
}
