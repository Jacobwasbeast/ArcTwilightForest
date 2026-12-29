using System;
using System.Collections.Generic;
using ArcTwilightForest.Building;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;

namespace ArcTwilightForest.Candles;

internal static class CandelabraShapes
{
    internal const int Sides = 4;
    internal const double Spacing = 0.3125;
    internal const double WallReach = 0.25;
    private const double FlameHeight = 0.9;

    private static readonly AABB[] s_hung =
    {
        PixelBox.Make(1, 7, 2, 15, 15, 6), PixelBox.Make(1, 1, 3.5, 15, 7, 4.5), PixelBox.Make(7.5, 1, 1, 8.5, 7, 7),
        PixelBox.Make(6, 2, 0, 10, 6, 1)
    };

    private static readonly AABB[] s_stood =
    {
        PixelBox.Make(1, 7, 6, 15, 15, 10), PixelBox.Make(1, 1, 7.5, 15, 7, 8.5),
        PixelBox.Make(7.5, 1, 5, 8.5, 7, 11), PixelBox.Make(6, 0, 6, 10, 1, 10)
    };

    private static readonly AABB[][] s_boxes = MakeBoxes();
    private static readonly Vector3d[][][] s_flames = MakeFlames();

    internal static AABB[] GetBoxes(bool onWall, Direction facing) => s_boxes[Index(onWall, facing)];

    internal static Vector3d[] GetFlames(bool onWall, Direction facing, int mask) =>
        s_flames[Index(onWall, facing)][mask];

    internal static Vector3d GetPlace(bool onWall, Direction facing, int place)
    {
        double along = (place - 1) * Spacing;
        double reach = onWall ? WallReach : 0.0;
        return new Vector3d(0.5 + Math.Abs(facing.StepZ) * along + facing.StepX * reach, 0.0,
            0.5 + Math.Abs(facing.StepX) * along + facing.StepZ * reach);
    }

    private static int Index(bool onWall, Direction facing) => facing.Data2D + (onWall ? Sides : 0);

    private static AABB[][] MakeBoxes()
    {
        var boxes = new AABB[Sides * 2][];
        for (int i = 0; i < Sides; ++i)
        {
            Direction facing = Direction.From2DDataValue(i);
            boxes[Index(false, facing)] = Array.ConvertAll(s_stood, box => PixelBox.Turn(box, facing));
            boxes[Index(true, facing)] = Array.ConvertAll(s_hung, box => PixelBox.Turn(box, facing));
        }

        return boxes;
    }

    private static Vector3d[][][] MakeFlames()
    {
        var flames = new Vector3d[Sides * 2][][];
        for (int i = 0; i < flames.Length; ++i)
        {
            flames[i] = new Vector3d[1 << CandelabraBlock.Places][];
            for (int mask = 0; mask < flames[i].Length; ++mask)
                flames[i][mask] = MakeRow(i >= Sides,
                    Direction.From2DDataValue(i % Sides), mask);
        }

        return flames;
    }

    private static Vector3d[] MakeRow(bool onWall, Direction facing, int mask)
    {
        var row = new List<Vector3d>();
        for (int place = 0; place < CandelabraBlock.Places; ++place)
            if ((mask & 1 << place) != 0)
                row.Add(GetPlace(onWall, facing, place) + new Vector3d(0.0, FlameHeight, 0.0));
        return row.ToArray();
    }
}
