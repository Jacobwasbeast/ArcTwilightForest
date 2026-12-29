using System;
using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Travellers.Moves;

internal static class DoubleJump
{
    private const float ExtraSafety = 2.0f;
    private const float Volume = 1.5f;
    private const float VoiceShare = 1.1f;
    private const float BasePitch = 0.98f;
    private const int WingTicks = 15;

    internal static ParticleType Puff { get; private set; }

    internal static void Register() => Puff = TwilightRegistry.AddParticle("double_jump");

    internal static float FindSafety(LivingEntity wearer) =>
        wearer is Player player && Upgrades.DoubleJump.IsWorking(player) && GearMotion.Of(player).HasSoftLanding
            ? ExtraSafety
            : 0.0f;

    internal static bool TryLeap(Player player)
    {
        GearMotion motion = GearMotion.Of(player);
        if (!motion.CanDoubleJump || player.OnGround || player.OnLadder() || player.IsFallFlying() ||
            player.IsSwimming() || player.Abilities.Flying || player.IsInWater() || player.IsInLava() ||
            player.IsPassenger())
            return false;
        double rising = player.Yd;
        Leap(player);
        double lift = Math.Max(rising, player.Yd);
        player.Yd = Math.Sqrt(lift * lift + motion.JumpBoost * motion.JumpBoost);
        motion.JumpBoost = 0.0;
        return true;
    }

    internal static void Leap(Player player)
    {
        GearMotion motion = GearMotion.Of(player);
        player.JumpFromGround();
        player.FallDistance = 0.0f;
        motion.CanDoubleJump = false;
        motion.HasSoftLanding = true;
        player.Level.PlaySound(player, player.X, player.Y, player.Z, TwilightSounds.DoubleJump, player.GetSoundSource(),
            Volume, (player.GetVoicePitch() - 1.0f) * VoiceShare + BasePitch, TwilightSounds.Range);
        BeatWings(player);
    }

    internal static void BeatWings(Player player)
    {
        GearMotion motion = GearMotion.Of(player);
        motion.Move = GearMove.DoubleJump;
        motion.MoveEndTick = player.TickCount + WingTicks;
    }

    internal static void Tick(Player player, GearMotion motion)
    {
        if (!Upgrades.DoubleJump.IsWorking(player))
        {
            motion.CanDoubleJump = false;
            motion.HasSoftLanding = false;
        }
        else if (player.OnGround || player.IsInWater() || player.IsInLava() || player.OnLadder())
        {
            motion.CanDoubleJump = true;
            motion.HasSoftLanding = false;
        }
    }
}
