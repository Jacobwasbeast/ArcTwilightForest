using System.Collections.Generic;
using ArcTwilightForest.Landmarks.FallenTrunks;
using ArcTwilightForest.Landmarks.HollowTrees;

namespace ArcTwilightForest.Landmarks.Scatter;

internal static class ScatterRules
{
    private static readonly List<ScatterRule> s_all = new();

    internal static IReadOnlyList<ScatterRule> All => s_all;

    internal static void Register()
    {
        var trees = new ScatterRule(new HollowOakStyle(), 7, 5, 34481210, 0.5f);
        var trunks = new ScatterRule(new FallenTrunkStyle(), 7, 5, 1275623845, 0.8f, new ScatterGap(trees, 1));
        s_all.Add(trees);
        s_all.Add(trunks);
    }
}
