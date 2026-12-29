using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Tower;

public sealed class BuilderPhase : IStringRepresentable
{
    private readonly string _name;

    private BuilderPhase(string name) => _name = name;

    internal static BuilderPhase Inactive { get; } = new("builder_inactive");
    internal static BuilderPhase Active { get; } = new("builder_active");
    internal static BuilderPhase Timeout { get; } = new("builder_timeout");

    internal static HashSet<BuilderPhase> All { get; } = new() { Inactive, Active, Timeout };

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
