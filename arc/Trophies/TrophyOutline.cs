using System;
using ArcTwilightForest.Building;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trophies;

internal sealed class TrophyOutline
{
    private const int Turns = 16;

    private readonly AABB[][] _floor;
    private readonly AABB[][] _wall;

    private TrophyOutline(AABB[][] floor, AABB[][] wall)
    {
        _floor = floor;
        _wall = wall;
    }

    internal static TrophyOutline Head { get; } =
        new(Repeat(PixelBox.Make(4, 0, 4, 12, 8, 12)), TurnAll(PixelBox.Make(4, 4, 8, 12, 12, 16)));

    internal static TrophyOutline Floating { get; } = MakeFloating();

    internal static TrophyOutline Wide { get; } =
        new(MakeWideFloor(), TurnAll(PixelBox.Make(3.25, 4, 8.5, 12.75, 14.5, 16)));

    internal AABB[] OnFloor(int turn) => _floor[turn];

    internal AABB[] OnWall(Direction side) => _wall[side.Data3D];

    private static TrophyOutline MakeFloating()
    {
        AABB box = PixelBox.Make(4, 8, 4, 12, 16, 12);
        return new TrophyOutline(Repeat(box), TurnAll(box));
    }

    private static AABB[][] Repeat(AABB box)
    {
        var boxes = new AABB[Turns][];
        Array.Fill(boxes, new[] { box });
        return boxes;
    }

    private static AABB[][] TurnAll(AABB north) =>
        Array.ConvertAll(Direction.Values.ToArray(), side => new[] { PixelBox.Turn(north, side) });

    private static AABB[][] MakeWideFloor()
    {
        AABB[] acrossX = { PixelBox.Make(3.25, 0, 4.5, 12.75, 10, 11.5) };
        AABB[] acrossZ = { PixelBox.Make(4.5, 0, 3.25, 11.5, 10, 12.75) };
        AABB[] corner = { PixelBox.Make(4.5, 0, 4.5, 11.5, 10, 11.5) };
        var boxes = new AABB[Turns][];
        for (int turn = 0; turn < Turns; ++turn)
            boxes[turn] = (turn % 8) switch
            {
                3 or 4 or 5 => acrossZ,
                2 or 6 => corner,
                _ => acrossX
            };
        return boxes;
    }
}
