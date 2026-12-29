using System;
using Arc.Api.Biomes;
using ConsolesForever.Core;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Terrain;

internal static class TwilightBiomes
{
    private const uint SkyColor = 0x20224A;
    private const uint FogColor = 0xC0FFD8;

    private static readonly TwilightBiome[] s_biomes = new TwilightBiome[(int)ForestBiome.Thornlands + 1];

    internal static TwilightBiome Get(ForestBiome kind) => s_biomes[(int)kind];

    internal static void Register()
    {
        Add("clearing", ForestBiome.Clearing, 0.8f, 0.4f);
        Add("dark_forest", ForestBiome.DarkForest, 0.7f, 0.8f, sky: 0, fog: 0, grass: BiomeTints.GetDarkGrass,
            foliage: BiomeTints.GetDarkFoliage);
        Add("dark_forest_center", ForestBiome.DarkForestCenter, 0.5f, 0.5f, sky: 0, fog: 0x493000,
            grass: BiomeTints.GetAutumnGrass, foliage: BiomeTints.GetAutumnFoliage);
        Add("dense_forest", ForestBiome.DenseForest, 0.7f, 0.8f, water: 0x005522);
        Add("dense_mushroom_forest", ForestBiome.DenseMushroomForest, 0.8f, 1.0f);
        Add("enchanted_forest", ForestBiome.EnchantedForest, 0.5f, 0.5f, grass: BiomeTints.GetEnchanted,
            foliage: BiomeTints.GetEnchanted, isDry: true);
        Add("final_plateau", ForestBiome.FinalPlateau, 1.0f, 0.2f);
        Add("fire_swamp", ForestBiome.FireSwamp, 1.0f, 0.4f, fog: 0x380A00, water: 0x6C2C2C,
            grass: _ => 0x572E23, foliage: _ => 0x64260F, isDry: true);
        Add("firefly_forest", ForestBiome.FireflyForest, 0.5f, 1.0f);
        Add("forest", ForestBiome.Forest, 0.5f, 0.5f);
        Add("glacier", ForestBiome.Glacier, 0.08f, 0.1f, sky: 0x130D28, fog: 0x361F88, isSnowy: true);
        Add("highlands", ForestBiome.Highlands, 0.4f, 0.7f);
        Add("lake", ForestBiome.Lake, 0.66f, 1.0f);
        Add("mushroom_forest", ForestBiome.MushroomForest, 0.8f, 0.8f);
        Add("oak_savannah", ForestBiome.OakSavannah, 0.9f, 0.0f);
        Add("snowy_forest", ForestBiome.SnowyForest, 0.09f, 0.9f, sky: 0x808080, fog: 0xFFFFFF,
            grass: _ => 0xFFFFFF, foliage: _ => 0xFFFFFF, isSnowy: true);
        Add("spooky_forest", ForestBiome.SpookyForest, 0.5f, 1.0f, fog: 0x827391, water: 0xBC8857,
            grass: BiomeTints.GetSpookyGrass, foliage: BiomeTints.GetSpookyFoliage);
        Add("stream", ForestBiome.Stream, 0.5f, 0.1f);
        Add("swamp", ForestBiome.Swamp, 0.8f, 0.9f, sky: 0x002112, fog: 0x003F21, water: 0x95B55F,
            grass: BiomeTints.GetSwampGrass, foliage: BiomeTints.GetSwampFoliage);
        Add("thornlands", ForestBiome.Thornlands, 0.3f, 0.2f);
    }

    private static void Add(string name, ForestBiome kind, float temperature, float downfall, uint sky = SkyColor,
        uint fog = FogColor, uint? water = null, Func<BlockPos, uint> grass = null,
        Func<BlockPos, uint> foliage = null, bool isDry = false, bool isSnowy = false)
    {
        s_biomes[(int)kind] = ArcBiomes.Register(TwilightRegistry.Id(name), (number, properties) =>
        {
            properties.SetTemperatureAndDownfall(temperature, downfall);
            if (isDry)
                properties.Dry();
            if (isSnowy)
                properties.Snow();
            return new TwilightBiome(number, properties, kind)
            {
                SkyColor = sky, FogColor = fog, WaterColor = water, WaterFogColor = water, GrassTint = grass,
                FoliageTint = foliage
            };
        });
    }
}
