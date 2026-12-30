using System.Collections.Generic;

namespace ArcTwilightForest.Feats;

internal static class TreeParts
{
    private static readonly string[] s_woods =
    {
        "twilight_oak", "canopy", "mangrove", "dark", "time", "transformation", "mining", "sorting"
    };
    private static readonly string[] s_shapes =
    {
        "{0}_log", "{0}_wood", "stripped_{0}_log", "stripped_{0}_wood", "hollow_{0}_log", "{0}_leaves",
        "{0}_planks", "{0}_stairs", "{0}_slab", "{0}_banister", "{0}_button", "{0}_fence", "{0}_fence_gate",
        "{0}_pressure_plate", "{0}_door", "{0}_trapdoor", "{0}_sign", "{0}_hanging_sign", "{0}_chest",
        "{0}_trapped_chest", "{0}_boat", "{0}_chest_boat", "{0}_drying_rack"
    };
    private static readonly string[] s_others =
    {
        "twilight_oak_sapling", "canopy_sapling", "mangrove_sapling", "darkwood_sapling", "time_sapling",
        "transformation_sapling", "mining_sapling", "sorting_sapling", "hollow_oak_sapling", "rainbow_oak_sapling",
        "rainbow_oak_leaves", "beanstalk_leaves", "thorn_leaves", "thorn_rose", "fallen_leaves", "giant_leaves",
        "giant_log", "huge_stalk", "hedge", "root", "root_strand", "mangrove_root", "liveroot", "liveroot_block",
        "canopy_bookshelf", "chiseled_canopy_bookshelf", "towerwood", "cracked_towerwood", "mossy_towerwood",
        "encased_towerwood"
    };

    internal static string[][] List()
    {
        var parts = new List<string[]>();
        foreach (string wood in s_woods)
        {
            foreach (string shape in s_shapes)
                parts.Add(new[] { shape.Replace("{0}", wood) });
        }

        foreach (string other in s_others)
            parts.Add(new[] { other });
        return parts.ToArray();
    }
}
