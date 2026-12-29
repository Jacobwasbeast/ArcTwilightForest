using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.HollowLogs;

public sealed class LogLining : IStringRepresentable
{
    private readonly string _name;

    private LogLining(string name, int index)
    {
        _name = name;
        Index = index;
    }

    internal static LogLining Empty { get; } = new("empty", 0);
    internal static LogLining Moss { get; } = new("moss", 1);
    internal static LogLining MossAndGrass { get; } = new("moss_and_grass", 2);
    internal static LogLining Snow { get; } = new("snow", 3);

    internal static HashSet<LogLining> All { get; } = new() { Empty, Moss, MossAndGrass, Snow };

    internal int Index { get; }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
