using System.Collections.Generic;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Templates;

internal static class WoodPalettes
{
    private const int CommonWeight = 8;
    private const int UncommonWeight = 4;
    private const int RareWeight = 3;
    private const int Weights = 16;

    private static readonly string[] s_common = { "spruce", "canopy" };
    private static readonly string[] s_uncommon = { "oak", "dark", "twilight_oak" };
    private static readonly string[] s_rare = { "birch", "jungle", "mangrove" };
    private static readonly string[] s_treasure = { "time", "transformation", "mining", "sorting" };

    internal static void AddSwap(List<BlockChange> changes, string wood, Random random)
    {
        string[] tier = PickTier(random.NextInt(Weights));
        string other = tier[random.NextInt(tier.Length)];
        if (other != wood)
            changes.Add(new WoodSwap(wood, other));
    }

    private static string[] PickTier(int roll)
    {
        if (roll < CommonWeight)
            return s_common;
        if (roll < CommonWeight + UncommonWeight)
            return s_uncommon;
        return roll < CommonWeight + UncommonWeight + RareWeight ? s_rare : s_treasure;
    }
}
