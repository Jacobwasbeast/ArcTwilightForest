using System;
using ArcTwilightForest.Building;
using ConsolesForever.Core;

namespace ArcTwilightForest.Fields;

internal sealed class FieldLink
{
    private const double Near = 7.0;
    private const double Far = 9.0;
    private const double Edge = 16.0;

    private static readonly FieldLink[] s_all =
    {
        new("down", Direction.Down), new("up", Direction.UP), new("north", Direction.North),
        new("south", Direction.South), new("west", Direction.West), new("east", Direction.East),
        new("down_north", Direction.Down, Direction.North), new("down_south", Direction.Down, Direction.South),
        new("down_west", Direction.Down, Direction.West), new("down_east", Direction.Down, Direction.East),
        new("up_north", Direction.UP, Direction.North), new("up_south", Direction.UP, Direction.South),
        new("up_west", Direction.UP, Direction.West), new("up_east", Direction.UP, Direction.East),
        new("north_west", Direction.North, Direction.West), new("north_east", Direction.North, Direction.East),
        new("south_west", Direction.South, Direction.West), new("south_east", Direction.South, Direction.East)
    };

    private readonly string _name;

    private FieldLink(string name, Direction first, Direction second = null)
    {
        _name = name;
        First = first;
        Second = second;
        int x = first.StepX + (second?.StepX ?? 0);
        int y = first.StepY + (second?.StepY ?? 0);
        int z = first.StepZ + (second?.StepZ ?? 0);
        Box = PixelBox.Make(Low(x), Low(y), Low(z), High(x), High(y), High(z));
    }

    internal static int Count => s_all.Length;
    internal static AABB Core { get; } = PixelBox.Make(Near, Near, Near, Far, Far, Far);

    internal Direction First { get; }
    internal Direction Second { get; }
    internal AABB Box { get; }

    internal static FieldLink At(int index) => s_all[index];

    internal static int IndexOf(string name) => Array.FindIndex(s_all, link => link._name == name);

    internal static int Mirror(int index, DirectionAxis axis)
    {
        Direction first = Flip(s_all[index].First, axis);
        Direction second = Flip(s_all[index].Second, axis);
        return Array.FindIndex(s_all, link => link.First == first && link.Second == second);
    }

    private static Direction Flip(Direction direction, DirectionAxis axis)
    {
        return direction != null && direction.Axis == axis ? direction.GetOpposite() : direction;
    }

    private static double Low(int step) => step < 0 ? 0.0 : step > 0 ? Far : Near;

    private static double High(int step) => step < 0 ? Near : step > 0 ? Edge : Far;
}
