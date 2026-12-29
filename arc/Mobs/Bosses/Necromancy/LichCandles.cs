using System;
using System.Collections.Generic;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Bosses.Necromancy;

internal static class LichCandles
{
    private const int RelightReach = 40;
    private const int Depth = 3;
    private const float FireVolume = 0.25f;

    internal static void Corrupt(Level level, BlockPos center, int tick, int ticks, bool isLast)
    {
        int reach = (int)(tick / 2.5f) + 2;
        int climb = tick / 2 + 2;
        int odds = Math.Max(ticks - tick, 2);
        foreach (BlockPos pos in BlockBox.Each(center.Offset(-reach, -Depth, -reach),
                     center.Offset(reach, climb, reach)))
            if (isLast || level.Random.NextInt(odds) == 1)
                Corrupt(level, pos);
    }

    internal static void Relight(Level level, BlockPos center)
    {
        var found = new List<BlockPos>();
        BlockPos low = center.Offset(-RelightReach, -Depth, -RelightReach);
        BlockPos high = center.Offset(RelightReach, RelightReach, RelightReach);
        for (int x = low.X >> 4; x <= high.X >> 4; ++x)
        for (int z = low.Z >> 4; z <= high.Z >> 4; ++z)
            if (level.HasChunkAt(new BlockPos(x << 4, center.Y, z << 4)))
                foreach (BlockPos pos in level.GetChunk(x, z).BlockEntityMap.Keys)
                    if (BlockBox.Contains(low, high, pos))
                        found.Add(pos);
        foreach (BlockPos pos in found)
            Relight(level, pos, level.GetBlockState(pos));
    }

    private static void Corrupt(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not ILightable lightable || lightable.GetLighting(state) != CandleLighting.Normal)
            return;
        if (lightable is CandleBlock candle)
        {
            level.SetBlockAndUpdate(pos, candle.Colour.Ominous.DefaultBlockState
                .SetValue(CandleStackBlock.Candles, state.GetValue(CandleStackBlock.Candles)));
            Hiss(level, pos, TwilightSounds.OminousWhoosh);
            return;
        }

        level.SetBlockAndUpdate(pos, lightable.WithLighting(state, CandleLighting.Ominous));
        Hiss(level, pos, TwilightSounds.CandelabraSparks);
    }

    private static void Relight(Level level, BlockPos pos, BlockState state)
    {
        if (state.GetBlock() is OminousCandleBlock candle)
        {
            level.SetBlockAndUpdate(pos, candle.Colour.Candle.DefaultBlockState
                .SetValue(CandleStackBlock.Candles, state.GetValue(CandleStackBlock.Candles))
                .SetValue(CandleBlock.Lit, true));
            Flare(level, pos, 1.5f);
        }
        else if (state.GetBlock() is ILightable lightable && lightable.GetLighting(state) == CandleLighting.Ominous)
        {
            level.SetBlockAndUpdate(pos, lightable.WithLighting(state, CandleLighting.Normal));
            Flare(level, pos, 1.15f);
        }
    }

    private static void Hiss(Level level, BlockPos pos, SoundEvent sound) =>
        level.PlaySound(null, pos, sound, SoundSource.Blocks, 0.5f,
            (level.Random.NextFloat() - level.Random.NextFloat()) * 0.2f + 0.75f, TwilightSounds.Range);

    private static void Flare(Level level, BlockPos pos, float pitch) =>
        level.PlaySound(null, pos, SoundEvents.FireAmbient, SoundSource.Blocks, FireVolume, pitch,
            TwilightSounds.Range);
}
