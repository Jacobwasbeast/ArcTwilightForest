using ConsolesForever.Blocks.Decoration;

namespace ArcTwilightForest.Banners;

public sealed class ForestPattern : BannerPattern
{
    private const char CraftingTab = '5';

    internal ForestPattern(uint id, string name) : base(id, TwilightForestMod.Id + ":" + name,
        TwilightForestMod.Id + "." + name, CraftingTab)
    {
    }
}
