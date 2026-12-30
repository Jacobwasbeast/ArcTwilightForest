using System;
using ArcTwilightForest.Landmarks;
using ConsolesForever.Core;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Levels.Dimensions;
using ConsolesForever.Levels.Generation;

namespace ArcTwilightForest.Terrain;

public sealed class TwilightDimension : Dimension
{
    private const float Dusk = 0.25965f;
    private const float CloudHeight = 160.0f;

    internal LandmarkAtlas Atlas { get; private set; }

    internal TwilightDimension() => SeaLevel = TerrainHeights.SeaLevel;

    public override void Init()
    {
        HasSkyLight = 1;
        SeaLevel = TerrainHeights.SeaLevel;
        var biomes = new TwilightBiomeSource(Level.GetSeed());
        BiomeSource = biomes;
        Atlas = new LandmarkAtlas(Level, biomes);
    }

    public override ChunkGenerator CreateRandomLevelGenerator() => new TwilightGenerator(Level);

    public override ChunkGenerator CreateFlatLevelSource() => CreateRandomLevelGenerator();

    public override float GetTimeOfDay(long time, float partialTick) => Dusk;

    public override float[] GetSunriseColor(float celestialAngle, float timeOfDay) => null;

    public override float GetCloudHeight() => CloudHeight;

    public override bool IsInfinite() => true;

    public override bool IsVast() => true;

    public override bool IsFoggyAt(int x, int z)
    {
        Biome biome = Level.GetBiome(new BlockPos(x, 0, z));
        return biome is TwilightBiome
        {
            Kind: ForestBiome.SpookyForest or ForestBiome.DarkForest or ForestBiome.DarkForestCenter
        };
    }
}
