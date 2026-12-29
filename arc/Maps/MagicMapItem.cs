using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Storage;

namespace ArcTwilightForest.Maps;

public sealed class MagicMapItem : ForestMapItem
{
    internal const byte Scale = 4;
    private const int BlockReach = 512;
    private const int CellWidth = 4;

    private static readonly (MaterialColor Colour, int Shade)[] s_colours = CreateColours();

    protected override int GetReach(Level level) => BlockReach >> Scale;

    protected override void Chart(ItemInstance map, Level level, Player player, MapItemSavedData data)
    {
        base.Chart(map, level, player, data);
        LandmarkMarks.AddNear(data, level, player.X, player.Z, BlockReach);
    }

    protected override byte GetPixel(ItemInstance map, Level level, MapItemSavedData data, int worldX, int worldZ,
        byte current)
    {
        if (current != 0 || level.GetBiomeSource() is not TwilightBiomeSource biomes)
            return current;
        ForestBiome biome = biomes.GetKind(worldX, worldZ);
        if (biomes.GetKind(worldX + CellWidth, worldZ) == ForestBiome.Stream ||
            biomes.GetKind(worldX, worldZ + CellWidth) == ForestBiome.Stream)
            biome = ForestBiome.Stream;
        (MaterialColor colour, int shade) = s_colours[(int)biome];
        return (byte)(colour.Id * 4 + shade);
    }

    private static (MaterialColor Colour, int Shade)[] CreateColours()
    {
        var colours = new (MaterialColor, int)[(int)ForestBiome.Thornlands + 1];
        colours[(int)ForestBiome.Clearing] = (MaterialColor.Grass, 2);
        colours[(int)ForestBiome.DarkForest] = (MaterialColor.ColorGreen, 3);
        colours[(int)ForestBiome.DarkForestCenter] = (MaterialColor.ColorOrange, 3);
        colours[(int)ForestBiome.DenseForest] = (MaterialColor.Plant, 0);
        colours[(int)ForestBiome.DenseMushroomForest] = (MaterialColor.ColorPink, 0);
        colours[(int)ForestBiome.EnchantedForest] = (MaterialColor.ColorCyan, 2);
        colours[(int)ForestBiome.FinalPlateau] = (MaterialColor.ColorSilver, 2);
        colours[(int)ForestBiome.FireSwamp] = (MaterialColor.Nether, 1);
        colours[(int)ForestBiome.FireflyForest] = (MaterialColor.Emerald, 1);
        colours[(int)ForestBiome.Forest] = (MaterialColor.Plant, 1);
        colours[(int)ForestBiome.Glacier] = (MaterialColor.Ice, 1);
        colours[(int)ForestBiome.Highlands] = (MaterialColor.Dirt, 0);
        colours[(int)ForestBiome.Lake] = (MaterialColor.Water, 3);
        colours[(int)ForestBiome.MushroomForest] = (MaterialColor.ColorOrange, 0);
        colours[(int)ForestBiome.OakSavannah] = (MaterialColor.Grass, 0);
        colours[(int)ForestBiome.SnowyForest] = (MaterialColor.Snow, 1);
        colours[(int)ForestBiome.SpookyForest] = (MaterialColor.ColorPurple, 0);
        colours[(int)ForestBiome.Stream] = (MaterialColor.Water, 1);
        colours[(int)ForestBiome.Swamp] = (MaterialColor.Diamond, 3);
        colours[(int)ForestBiome.Thornlands] = (MaterialColor.Wood, 3);
        return colours;
    }
}
