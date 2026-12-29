using System.Collections.Generic;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal static class RenamedParents
{
    private const string BottomLeft = "minecraft:block/door_bottom";
    private const string BottomRight = "minecraft:block/door_bottom_rh";
    private const string TopLeft = "minecraft:block/door_top";
    private const string TopRight = "minecraft:block/door_top_rh";

    private static readonly Dictionary<string, string> s_names = new()
    {
        ["minecraft:block/door_bottom_left"] = BottomLeft,
        ["minecraft:block/door_bottom_left_open"] = BottomRight,
        ["minecraft:block/door_bottom_right"] = BottomRight,
        ["minecraft:block/door_bottom_right_open"] = BottomLeft,
        ["minecraft:block/door_top_left"] = TopLeft,
        ["minecraft:block/door_top_left_open"] = TopRight,
        ["minecraft:block/door_top_right"] = TopRight,
        ["minecraft:block/door_top_right_open"] = TopLeft
    };

    internal static void Apply(JsonValue model)
    {
        if (model.Members.TryGetValue("parent", out JsonValue parent)
            && s_names.TryGetValue(parent.Text, out string name))
            parent.Text = name;
    }
}
