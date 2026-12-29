using System.Collections.Generic;

namespace ArcTwilightForest.Terrain.Decoration;

internal static class ForestGrowths
{
    private static readonly List<ForestGrowth> s_all = new();

    internal static IReadOnlyList<ForestGrowth> All => s_all;

    internal static void Register()
    {
        LakeGrowths.Add(s_all);
        StoneGrowths.Add(s_all);
        CaveGrowths.Add(s_all);
        GrassGrowths.Add(s_all);
        BushGrowths.Add(s_all);
        RuinGrowths.Add(s_all);
        TreeGrowths.Add(s_all);
        MushroomGrowths.Add(s_all);
        SwampGrowths.Add(s_all);
        SpookyGrowths.Add(s_all);
        SnowGrowths.Add(s_all);
    }
}
