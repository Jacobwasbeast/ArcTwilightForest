using System;
using Arc.Api.Biomes;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain;

public sealed class TwilightBiome : ArcBiome
{
    internal TwilightBiome(BiomeIDs number, BiomeProperties properties, ForestBiome kind) : base(number, properties)
    {
        Kind = kind;
        Monsters.Clear();
        Creatures.Clear();
        WaterCreatures.Clear();
        Chickens.Clear();
        Wolves.Clear();
        Squid.Clear();
        MushroomCows.Clear();
        Slimes.Clear();
        AmbientCreatures.Clear();
    }

    internal ForestBiome Kind { get; }
    internal Func<BlockPos, uint> GrassTint { get; init; }
    internal Func<BlockPos, uint> FoliageTint { get; init; }

    public override float GetTemperature(BlockPos pos) => Temperature;

    public override uint GetGrassColor(BlockPos pos) => GrassTint?.Invoke(pos) ?? base.GetGrassColor(pos);

    public override uint GetFoliageColor(BlockPos pos) => FoliageTint?.Invoke(pos) ?? base.GetFoliageColor(pos);

    public override void Decorate(Level level, Random random, BlockPos pos)
    {
    }
}
