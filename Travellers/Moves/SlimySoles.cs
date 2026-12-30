using System;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Travellers.Moves;

internal static class SlimySoles
{
    private const double KeptEnergy = 0.5;
    private const double Gravity = 0.08;
    private const float Volume = 0.5f;
    private const double BaseSplash = 0.2;
    private const double BiggestSplash = 2.5;
    private const int CrumbsPerSplash = 40;
    private const float CrumbSpeed = 0.15f;

    internal static bool Catches(LivingEntity wearer, float distance, float harm)
    {
        if (wearer is not Player player || player.IsSneaking() || !Upgrades.SlimySoles.IsWorking(player) ||
            player.CalculateFallDamage(distance, harm) < 1)
            return false;
        GearMotion motion = GearMotion.Of(player);
        double energy = player.Level.IsClientSide ? player.Yd * player.Yd : 2.0 * Gravity * distance;
        motion.Bounce = Math.Sqrt(energy * KeptEnergy);
        motion.JumpBoost = motion.Bounce;
        return true;
    }

    internal static void Tick(Player player, GearMotion motion)
    {
        motion.Rebound = 0.0;
        if (motion.Bounce <= 0.0)
        {
            if (player.OnGround && player.Yd <= 0.0)
                motion.JumpBoost = 0.0;
            return;
        }

        player.Level.PlaySound(player, player.X, player.Y, player.Z, SoundEvents.SlimeJump, player.GetSoundSource(),
            Volume, 1.0f, TwilightSounds.Range);
        if (player.Level is ServerLevel level)
            Splash(level, player, motion.Bounce);
        else
            player.Yd = Math.Sqrt(player.Yd * player.Yd + motion.Bounce * motion.Bounce);
        motion.Rebound = player.Yd;
        motion.Bounce = 0.0;
    }

    private static void Splash(ServerLevel level, Player player, double bounce)
    {
        int count = (int)(CrumbsPerSplash * Math.Min(BaseSplash + bounce, BiggestSplash));
        level.SendParticles(ParticleType.ParticleBlockDust, false, player.X, player.Y, player.Z, count, 0.0, 0.0, 0.0,
            CrumbSpeed, new[] { Block.GetStateId(Blocks.SlimeBlock.DefaultBlockState) });
    }
}
