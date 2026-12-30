using System;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Paintings;

internal sealed class PaintingFade
{
    internal PaintingFade(JsonValue json)
    {
        Kind = json.Members["type"].Text switch
        {
            "distance" => PaintingFadeKind.Distance,
            "lightning" => PaintingFadeKind.Lightning,
            "day_time" => PaintingFadeKind.DayTime,
            "sine_time" => PaintingFadeKind.Wave,
            "holding_item" => PaintingFadeKind.HeldItem,
            "mob_effect_category" => PaintingFadeKind.HarmfulEffect,
            { } unknown => throw new FormatException("Unknown painting fade " + unknown)
        };
        Speed = PaintingArts.ReadNumber(json, "multiplier");
        IsInverted = json.Members["invert"].Text == "true";
        Least = PaintingArts.ReadNumber(json, "min");
        Most = PaintingArts.ReadNumber(json, "max");
        From = PaintingArts.ReadNumber(json, "from");
        To = PaintingArts.ReadNumber(json, "to");
        ItemName = json.Members.TryGetValue("item_stack", out JsonValue stack) ? stack.Members["id"].Text : null;
    }

    internal PaintingFadeKind Kind { get; }
    internal float Speed { get; }
    internal bool IsInverted { get; }
    internal float Least { get; }
    internal float Most { get; }
    internal float From { get; }
    internal float To { get; }
    internal string ItemName { get; }
}
