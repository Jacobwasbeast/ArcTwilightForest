using System;
using ArcTwilightForest.Landmarks.Templates;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Camps;

internal static class CampColours
{
    private const string Tents = "camp/tent/";
    private const string Lumber = "camp/deco/lumber";
    private const string Wool = "minecraft:light_gray_wool";
    private const string Bed = "minecraft:red_bed";
    private const string Log = "twilightforest:twilight_oak_log";

    private static readonly TemplatePool s_wools = new(
        new[]
        {
            "minecraft:white_wool", Wool, "minecraft:gray_wool", "minecraft:brown_wool", "minecraft:green_wool",
            "minecraft:blue_wool", "minecraft:red_wool", "minecraft:lime_wool"
        }, new[] { 10, 10, 10, 10, 10, 10, 10, 1 });
    private static readonly TemplatePool s_beds = new(
        new[]
        {
            Bed, "minecraft:light_blue_bed", "minecraft:lime_bed", "minecraft:orange_bed",
            "minecraft:light_gray_bed"
        }, new[] { 1, 1, 1, 1, 1 });
    private static readonly TemplatePool s_logs = new(
        new[] { Log, "twilightforest:canopy_log", "minecraft:oak_log", "minecraft:birch_log" },
        new[] { 100, 90, 80, 70 });

    internal static BlockChange[] Pick(string name, Random random)
    {
        if (name.StartsWith(Tents, StringComparison.Ordinal))
        {
            return new BlockChange[]
            {
                new BlockSwap(Wool, s_wools.Pick(random)), new BlockSwap(Bed, s_beds.Pick(random))
            };
        }

        return name.StartsWith(Lumber, StringComparison.Ordinal)
            ? new BlockChange[] { new BlockSwap(Log, s_logs.Pick(random)) }
            : Array.Empty<BlockChange>();
    }
}
