using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Levels.Chunks;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain;

internal sealed class TwilightSurface
{
    private const int BedrockDepth = 5;
    private const int HollowFloor = TerrainHeights.SeaLevel - 4;
    private const int DrySoilDepth = 6;
    private const int NoWater = -1;
    private const double Roughness = 2.75;
    private const double AverageDepth = 3.0;
    private const double DepthJitter = 0.25;
    private const double PatchLimit = 2.25 / 8.25;

    private readonly BlockState _air = GameBlocks.Air.DefaultBlockState;
    private readonly BlockState _stone = GameBlocks.Stone.DefaultBlockState;
    private readonly BlockState _water = GameBlocks.Water.DefaultBlockState;
    private readonly BlockState _bedrock = GameBlocks.Bedrock.DefaultBlockState;
    private readonly BlockState _dirt = GameBlocks.Dirt.DefaultBlockState;
    private readonly BlockState _coarseDirt = Block.StateById(Block.GetStateIdForData(BlockId.Dirt, 1));
    private readonly BlockState _podzol = Block.StateById(Block.GetStateIdForData(BlockId.Dirt, 2));
    private readonly BlockState _grass = GameBlocks.GrassBlock.DefaultBlockState;
    private readonly BlockState _sand = GameBlocks.Sand.DefaultBlockState;
    private readonly BlockState _gravel = GameBlocks.Gravel.DefaultBlockState;
    private readonly BlockState _snow = GameBlocks.SnowBlock.DefaultBlockState;
    private readonly BlockState _deadrock = TwilightMasonry.Deadrock.DefaultBlockState;
    private readonly BlockState _crackedDeadrock = TwilightMasonry.CrackedDeadrock.DefaultBlockState;
    private readonly BlockState _weatheredDeadrock = TwilightMasonry.WeatheredDeadrock.DefaultBlockState;

    private double _noise;
    private int _soilDepth;

    internal void Build(ChunkPrimer primer, int x, int z, int top, ForestBiome biome, double noise, Random random)
    {
        _noise = noise;
        _soilDepth = (int)(noise * Roughness + AverageDepth + random.NextDouble() * DepthJitter);
        int above = 0;
        int water = NoWater;
        for (int y = top; y >= 0; --y)
        {
            BlockState state = primer.GetState(x, y, z);
            if (state == _air)
            {
                above = 0;
                water = NoWater;
            }
            else if (state == _water)
            {
                if (water == NoWater)
                    water = y + 1;
            }
            else
            {
                ++above;
                if (state != _stone)
                    continue;
                BlockState ground = random.NextInt(BedrockDepth) >= y ? _bedrock : Pick(biome, y, above, water);
                if (ground != null)
                    primer.SetState(x, y, z, ground);
            }
        }
    }

    private BlockState Pick(ForestBiome biome, int y, int above, int water)
    {
        bool isFloor = above <= 1;
        bool isDry = water == NoWater || y >= water - 1;
        bool isSoil = above <= 1 + _soilDepth && (water == NoWater || y + above >= water - DrySoilDepth - _soilDepth);
        switch (biome)
        {
            case ForestBiome.Thornlands:
            case ForestBiome.FinalPlateau:
                return isFloor ? _weatheredDeadrock : isSoil ? _crackedDeadrock : _deadrock;
            case ForestBiome.Highlands when isFloor && _noise >= PatchLimit:
                return _coarseDirt;
            case ForestBiome.Highlands when isFloor && _noise >= -PatchLimit:
                return isDry ? _podzol : _dirt;
            case ForestBiome.SnowyForest when isFloor:
                return isDry ? _snow : _dirt;
            case ForestBiome.SnowyForest when isSoil:
                return _dirt;
            case ForestBiome.Glacier when isFloor || isSoil:
                return _gravel;
            case ForestBiome.Lake or ForestBiome.Stream when isFloor:
                return isDry ? _grass : _sand;
            case ForestBiome.Swamp or ForestBiome.FireSwamp when isFloor:
                return isDry ? _grass : _dirt;
            default:
                return PickCommon(y, above, isFloor, isDry, isSoil);
        }
    }

    private BlockState PickCommon(int y, int above, bool isFloor, bool isDry, bool isSoil)
    {
        bool isAboveHollows = y + above >= HollowFloor + _soilDepth;
        if (isFloor && isDry && isAboveHollows)
            return _grass;
        if (isFloor && !isDry && !isAboveHollows)
            return _dirt;
        return isSoil && isAboveHollows ? _dirt : null;
    }
}
