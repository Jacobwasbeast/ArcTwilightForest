using System.Collections.Generic;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal static class RenamedArt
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
        ["minecraft:block/door_top_right_open"] = TopLeft,
        ["minecraft:block/candle_lit"] = "twilightforest:block/candle_lit",
        ["minecraft:block/short_grass"] = "minecraft:block/grass"
    };

    internal static void Apply(JsonValue model)
    {
        if (model.Members.TryGetValue("parent", out JsonValue parent))
            Rename(parent);
        if (!model.Members.TryGetValue("textures", out JsonValue textures))
            return;
        foreach (JsonValue texture in textures.Members.Values)
            Rename(texture);
    }

    private static void Rename(JsonValue value)
    {
        if (s_names.TryGetValue(value.Text, out string name))
            value.Text = name;
    }
}
