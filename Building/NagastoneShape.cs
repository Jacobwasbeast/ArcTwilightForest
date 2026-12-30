using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Building;

public sealed class NagastoneShape : IStringRepresentable
{
    private static readonly List<NagastoneShape> s_values = new();

    private readonly string _name;
    private readonly Direction _first;
    private readonly Direction _second;

    private NagastoneShape(string name, Direction first, Direction second)
    {
        _name = name;
        _first = first;
        _second = second;
        Index = s_values.Count;
        s_values.Add(this);
    }

    internal static NagastoneShape Solid { get; } = new("solid", null, null);

    private static readonly NagastoneShape[] s_bends =
    {
        new("north_down", Direction.North, Direction.Down), new("south_down", Direction.South, Direction.Down),
        new("west_down", Direction.West, Direction.Down), new("east_down", Direction.East, Direction.Down),
        new("north_up", Direction.North, Direction.UP), new("south_up", Direction.South, Direction.UP),
        new("east_up", Direction.East, Direction.UP), new("west_up", Direction.West, Direction.UP),
        new("axis_x", Direction.West, Direction.East), new("axis_y", Direction.Down, Direction.UP),
        new("axis_z", Direction.North, Direction.South)
    };

    internal int Index { get; }

    internal static HashSet<NagastoneShape> All => new(s_values);

    internal static NagastoneShape At(int index) => s_values[index % s_values.Count];

    internal static NagastoneShape Join(Direction first, Direction second)
    {
        if (first == second)
            second = first.GetOpposite();
        foreach (NagastoneShape bend in s_bends)
        {
            if (bend._first == first && bend._second == second || bend._first == second && bend._second == first)
                return bend;
        }

        return Solid;
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
