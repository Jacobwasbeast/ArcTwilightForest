using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcTwilightForest.Ironwork;

public sealed class FencePost : IStringRepresentable
{
    private readonly string _name;

    private FencePost(string name) => _name = name;

    internal static FencePost None { get; } = new("none");
    internal static FencePost Post { get; } = new("post");
    internal static FencePost Capped { get; } = new("capped");

    internal static HashSet<FencePost> All { get; } = new() { None, Post, Capped };

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
