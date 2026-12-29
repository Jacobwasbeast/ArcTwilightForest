using System;
using System.Collections.Generic;
using ArcTwilightForest.Clouds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Rendering.Weather;

internal static class CloudSplashes
{
    private const int ColumnsPerSplash = 4;
    private const int FewestParticles = 2;
    private const int SoundRate = 8;
    private const double Lift = 0.1;

    internal static void Tick(Minecraft client, MultiplayerLocalPlayer player, List<CloudColumn> columns)
    {
        if (columns.Count == 0 || client.Options.Particles >= FewestParticles)
            return;
        Random random = player.Level.Random;
        int splashes = (columns.Count + ColumnsPerSplash - 1) / ColumnsPerSplash >> client.Options.Particles;
        bool isHeard = random.NextInt(SoundRate) == 0;
        for (int i = 0; i < splashes; ++i)
        {
            CloudColumn column = columns[random.NextInt(columns.Count)];
            if (column.Falling != CloudRain.Rain)
                continue;
            Splash(player.Level, column, random);
            if (!isHeard)
                continue;
            isHeard = false;
            bool isAbove = column.Bottom > player.Y + 1.0;
            player.Level.PlayLocalSound(column.X, column.Bottom, column.Z,
                isAbove ? SoundEvents.WeatherRainAbove : SoundEvents.WeatherRain, SoundSource.Weather,
                isAbove ? 0.1f : 0.2f, isAbove ? 0.5f : 1.0f, false, 16.0f);
        }
    }

    private static void Splash(Level level, CloudColumn column, Random random)
    {
        var ground = new BlockPos(column.X, column.Bottom - 1, column.Z);
        BlockState state = level.GetBlockState(ground);
        if (!CloudWeather.Stops(state))
            return;
        bool isHot = state.GetMaterial() == Material.Lava || state.GetBlock() == GameBlocks.MagmaBlock;
        double height = state.GetShape(level, ground)?.MaxY ?? 1.0;
        level.AddParticle(isHot ? ParticleType.ParticleSmoke : ParticleType.ParticleDroplet,
            ground.X + random.NextDouble(), ground.Y + height + Lift, ground.Z + random.NextDouble(), 0.0, 0.0, 0.0,
            Array.Empty<int>());
    }
}
