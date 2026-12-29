using ConsolesForever.Menus;

namespace ArcTwilightForest.Banners;

internal static class TwilightBanners
{
    private const uint FirstId = 0x54460000;

    private static readonly string[] s_names =
    {
        "naga", "lich", "minoshroom", "hydra", "knight_phantom", "ur_ghast", "alpha_yeti", "snow_queen"
    };

    internal static void Register()
    {
        uint id = FirstId;
        foreach (string pattern in s_names)
        {
            var added = new ForestPattern(id++, pattern);
            LoomMenu.Patterns.Add(added);
            string item = pattern + "_banner_pattern";
            TwilightRegistry.AddItem(item, new ForestPatternItem(added, item), TwilightShelves.Items);
        }
    }
}
