using System;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Candles;

internal static class CandleFlames
{
    private const float SmokeOdds = 0.3f;
    private const float CrackleOdds = 0.17f;
    private const float CrackleVolume = 0.25f;
    private const float SnuffVolume = 0.4f;
    private const float SnuffPitch = 1.6f;
    private const int BurstFlames = 5;
    private const double BurstSpeed = 0.015;
    private const double SmokeRise = 0.025;
    private static readonly int[] s_none = Array.Empty<int>();

    internal static ParticleType Small { get; private set; }
    internal static ParticleType Dim { get; private set; }
    internal static ParticleType Ominous { get; private set; }

    internal static void Register()
    {
        Small = TwilightRegistry.AddParticle("small_flame");
        Dim = TwilightRegistry.AddParticle("dim_flame");
        Ominous = TwilightRegistry.AddParticle("ominous_flame");
    }

    internal static bool IsLit(BlockState state) =>
        state.GetBlock() is ILightable lightable && lightable.GetLighting(state) != CandleLighting.None;

    internal static bool CanLight(Level level, BlockPos pos, BlockState state) =>
        state.GetBlock() is ILightable lightable && lightable.GetLighting(state) == CandleLighting.None &&
        lightable.GetFlames(state).Length > 0 && !IsWet(level, pos);

    internal static bool CanTend(Level level, BlockPos pos, BlockState state, Player player, ItemInstance held) =>
        held.IsEmpty() ? player.Abilities.MayBuild && IsLit(state) : IsLighter(held) && CanLight(level, pos, state);

    internal static bool Tend(Level level, BlockPos pos, BlockState state, Player player, ItemInstance held)
    {
        if (!CanTend(level, pos, state, player, held))
            return false;
        if (level.IsClientSide)
            return true;
        if (held.IsEmpty())
        {
            Extinguish(level, pos, state);
            return true;
        }

        Change(level, pos, state, CandleLighting.Normal);
        bool isFlint = held.GetItem() == Items.FlintAndSteel;
        level.PlaySound(null, pos, isFlint ? SoundEvents.FlintandsteelUse : SoundEvents.FireballShoot,
            SoundSource.Blocks, 1.0f, level.Random.NextFloat() * 0.4f + 0.8f, TwilightSounds.Range);
        if (isFlint)
            held.HurtAndBreak(1, player);
        else if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return true;
    }

    internal static void Catch(Level level, BlockPos pos, BlockState state, Entity projectile)
    {
        if (!level.IsClientSide && projectile.IsOnFire() && CanLight(level, pos, state))
            Change(level, pos, state, CandleLighting.Normal);
    }

    internal static void Extinguish(Level level, BlockPos pos, BlockState state)
    {
        if (level is ServerLevel server)
            foreach (Vector3d flame in ((ILightable)state.GetBlock()).GetFlames(state))
                server.SendParticles(ParticleType.ParticleSmoke, false, pos.X + flame.X, pos.Y + flame.Y,
                    pos.Z + flame.Z, 0, 0.0, SmokeRise, 0.0, 1.0, null);
        Change(level, pos, state, CandleLighting.None);
        level.PlaySound(null, pos, SoundEvents.GenericExtinguishFire, SoundSource.Blocks, SnuffVolume, SnuffPitch,
            TwilightSounds.Range);
    }

    internal static void Drown(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && IsLit(state) && IsWet(level, pos))
            Extinguish(level, pos, state);
    }

    internal static void Change(Level level, BlockPos pos, BlockState state, CandleLighting lighting) =>
        level.SetBlock(pos, ((ILightable)state.GetBlock()).WithLighting(state, lighting),
            Block.UpdateAll | Block.UpdateImmediate, false);

    internal static void Burst(Level level, BlockPos pos, Vector3d[] flames, ParticleType type)
    {
        if (level is not ServerLevel server)
            return;
        foreach (Vector3d flame in flames)
            server.SendParticles(type, false, pos.X + flame.X, pos.Y + flame.Y, pos.Z + flame.Z, BurstFlames, 0.0,
                0.0, 0.0, BurstSpeed, null);
    }

    internal static void Animate(Level level, BlockPos pos, BlockState state, Random random)
    {
        var lightable = (ILightable)state.GetBlock();
        CandleLighting lighting = lightable.GetLighting(state);
        if (lighting == CandleLighting.None)
            return;
        foreach (Vector3d flame in lightable.GetFlames(state))
            Flicker(level, pos.X + flame.X, pos.Y + flame.Y, pos.Z + flame.Z, lighting, random);
    }

    internal static void Flicker(Level level, double x, double y, double z, CandleLighting lighting, Random random)
    {
        float chance = random.NextFloat();
        if (chance < SmokeOdds && lighting == CandleLighting.Normal)
            level.AddParticle(ParticleType.ParticleSmoke, x, y, z, 0.0, 0.0, 0.0, s_none);
        if (chance < CrackleOdds)
            level.PlayLocalSound(x, y, z, SoundEvents.FireAmbient, SoundSource.Blocks,
                CrackleVolume * (1.0f + random.NextFloat()), random.NextFloat() * 0.7f + 0.3f, false,
                TwilightSounds.Range);
        level.AddParticle(GetFlame(lighting), x, y, z, 0.0, 0.0, 0.0, s_none);
    }

    internal static bool IsWet(Level level, BlockPos pos) =>
        level.GetExtraBlockState(pos).GetMaterial() == Material.Water;

    internal static bool IsLighter(ItemInstance held) =>
        held.GetItem() == Items.FlintAndSteel || held.GetItem() == Items.FireCharge;

    private static ParticleType GetFlame(CandleLighting lighting)
    {
        if (lighting == CandleLighting.Dim)
            return Dim;
        return lighting == CandleLighting.Ominous ? Ominous : Small;
    }
}
