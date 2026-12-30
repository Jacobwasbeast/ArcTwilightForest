using System;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Loading;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class TowerPools
{
    internal const int SmallestRoom = 0;
    internal const int LargestRoom = 3;

    private static readonly string[] s_sizes = { "3x3", "5x5", "7x7", "9x9" };
    private static readonly Deferred<TemplatePools> s_pools = new(() => new TemplatePools("lich_tower"));

    internal static TemplatePool Get(string name) => s_pools.Value[name];

    internal static TemplatePool GetRooms(int size) => Get(s_sizes[size]);

    internal static TemplatePool GetRooms(int size, string kind) => Get(s_sizes[size] + "/" + kind);
}
