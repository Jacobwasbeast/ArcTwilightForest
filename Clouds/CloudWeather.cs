using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Biomes;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Clouds;

internal sealed class CloudWeather
{
    internal const int Reach = 32;
    private const float ColdestRain = 0.15f;
    private const int BrightestSnow = 9;

    private readonly bool _isConstant;
    private readonly CloudRain _falling;

    private CloudWeather(bool isConstant, CloudRain falling)
    {
        _isConstant = isConstant;
        _falling = falling;
    }

    internal static CloudWeather Natural { get; } = new(false, CloudRain.None);
    internal static CloudWeather Dry { get; } = new(true, CloudRain.None);
    internal static CloudWeather Rainy { get; } = new(true, CloudRain.Rain);
    internal static CloudWeather Snowy { get; } = new(true, CloudRain.Snow);

    internal CloudRain At(Level level, BlockPos pos)
    {
        if (_isConstant)
            return _falling;
        if (level.GetRainLevel(1.0f) <= 0.0f)
            return CloudRain.None;
        Biome biome = level.GetBiome(pos);
        if (!biome.HasRain() && !biome.HasSnow())
            return CloudRain.None;
        return biome.GetTemperature(pos) < ColdestRain ? CloudRain.Snow : CloudRain.Rain;
    }

    internal float StrengthAt(Level level, float partialTick) => _isConstant ? 1.0f : level.GetRainLevel(partialTick);

    internal static BlockPos FindGround(Level level, BlockPos cloud)
    {
        BlockPos ground = cloud.Below();
        while (ground.Y > 0 && cloud.Y - ground.Y < Reach && !Stops(level.GetBlockState(ground)))
            ground = ground.Below();
        return ground;
    }

    internal static bool Stops(BlockState state)
    {
        Material material = state.GetMaterial();
        return material.BlocksMotion() || material.IsLiquid();
    }

    internal static void Drop(Level level, BlockPos cloud, CloudRain falling)
    {
        BlockPos ground = FindGround(level, cloud);
        if (ground.Y <= 0 || ground == cloud.Below())
            return;
        if (falling == CloudRain.Snow)
            LaySnow(level, ground.Above());
        else
            level.GetBlock(ground).HandleRain(level, ground);
    }

    private static void LaySnow(Level level, BlockPos pos)
    {
        if (level.IsEmptyBlock(pos) && level.GetBrightness(LightLayerVariety.Block, pos) <= BrightestSnow
                                    && GameBlocks.Snow.MayPlace(level, pos))
            level.SetBlockAndUpdate(pos, GameBlocks.Snow.DefaultBlockState);
    }
}
