using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Jets;

public sealed class JetPhase : IStringRepresentable
{
    private readonly string _name;

    private JetPhase(string name) => _name = name;

    internal static JetPhase Idle { get; } = new("idle");
    internal static JetPhase Popping { get; } = new("popping");
    internal static JetPhase Flame { get; } = new("flame");
    internal static JetPhase Timeout { get; } = new("timeout");

    internal static HashSet<JetPhase> All { get; } = new() { Idle, Popping, Flame, Timeout };

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
