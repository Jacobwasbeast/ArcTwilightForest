using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.HollowLogs;

public sealed class LogClimb : IStringRepresentable
{
    private readonly string _name;

    private LogClimb(string name, int index)
    {
        _name = name;
        Index = index;
    }

    internal static LogClimb Vine { get; } = new("vine", 0);
    internal static LogClimb Ladder { get; } = new("ladder", 1);

    internal static HashSet<LogClimb> All { get; } = new() { Vine, Ladder };

    internal int Index { get; }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
