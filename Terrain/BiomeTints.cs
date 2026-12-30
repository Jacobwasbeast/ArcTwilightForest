using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;

namespace ArcTwilightForest.Terrain;

internal static class BiomeTints
{
    private const int BlocksPerChunk = 16;
    private const uint EvenChannels = 0xFEFEFE;
    private const uint SwampShade = 0x4E0E4E;
    private const uint DarkShade = 0x1E0E4E;
    private const uint EnchantedGreen = 0x00FF00;
    private const int EnchantedWave = 512;
    private const double NoiseScale = 0.0225;
    private const double SpookyLimit = 0.6;

    internal static uint GetSwampGrass(BlockPos pos) => Shade(GrassColor.Get(0.8, 0.9), SwampShade);

    internal static uint GetSwampFoliage(BlockPos pos) => Shade(FoliageColor.Get(0.8, 0.9), SwampShade);

    internal static uint GetDarkGrass(BlockPos pos) => Shade(GrassColor.Get(0.7, 0.8), DarkShade);

    internal static uint GetDarkFoliage(BlockPos pos) => Shade(FoliageColor.Get(0.7, 0.8), DarkShade);

    internal static uint GetAutumnGrass(BlockPos pos) => GetNoise(pos) < -0.2 ? 0x667540u : 0x554114u;

    internal static uint GetAutumnFoliage(BlockPos pos) => Center(GetNoise(pos)) < -0.1 ? 0xF9821Eu : 0xE94E14u;

    internal static uint GetSpookyGrass(BlockPos pos) => Blend(0xC43323, 0x5BC423, Soften(pos, 0.1));

    internal static uint GetSpookyFoliage(BlockPos pos) => Blend(0xFF0101, 0x49FF01, Soften(pos, 0.2));

    internal static uint GetEnchanted(BlockPos pos)
    {
        BlockPos center = LandmarkGrid.GetNearestCenter(pos.X / BlocksPerChunk, pos.Z / BlocksPerChunk);
        double x = center.X - pos.X;
        double z = center.Z - pos.Z;
        int shade = (int)Math.Sqrt(x * x + z * z) * BlocksPerChunk % EnchantedWave;
        if (shade >= EnchantedWave / 2)
            shade = EnchantedWave - 1 - shade;
        return EnchantedGreen + (uint)(EnchantedWave / 2 - 1 - shade);
    }

    private static double Soften(BlockPos pos, double share)
    {
        double noise = Center(GetNoise(pos));
        return noise > SpookyLimit ? noise * share : noise;
    }

    private static double GetNoise(BlockPos pos)
    {
        return Biome.TemperatureNoise.GetValue(pos.X * NoiseScale, pos.Z * NoiseScale);
    }

    private static double Center(double noise) => (noise + 1.0) / 2.0;

    private static uint Shade(uint color, uint shade) => ((color & EvenChannels) + shade) / 2;

    private static uint Blend(uint first, uint second, double share)
    {
        const uint OuterChannels = 0xFF00FF;
        const uint MiddleChannel = 0x00FF00;
        uint right = (uint)(256 * Math.Clamp(share, 0.0, 1.0));
        uint left = 256 - right;
        return ((first & OuterChannels) * left + (second & OuterChannels) * right >> 8 & OuterChannels)
               | ((first & MiddleChannel) * left + (second & MiddleChannel) * right >> 8 & MiddleChannel);
    }
}
