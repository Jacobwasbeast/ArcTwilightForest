using System;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Travellers.Moves;

internal static class SideStep
{
    private const int DoubleTapTicks = 4;
    private const int RechargeTicks = 40;
    private const int WingTicks = 11;
    private const double Push = 1.6;

    internal static bool TryStep(Player player, float strafe)
    {
        GearMotion motion = GearMotion.Of(player);
        bool isTappedAgain = strafe != 0.0f && motion.LastStrafe == 0.0f &&
            MathF.Sign(strafe) == MathF.Sign(motion.LastStrafeSide) &&
            player.TickCount - motion.LastStrafeTick < DoubleTapTicks;
        motion.LastStrafe = strafe;
        if (strafe != 0.0f)
        {
            motion.LastStrafeSide = strafe;
            motion.LastStrafeTick = player.TickCount;
        }

        if (!isTappedAgain || player.TickCount - motion.LastStepTick <= RechargeTicks || player.IsFallFlying() ||
            !Upgrades.SideStep.IsWorking(player))
            return false;
        bool isLeft = strafe > 0.0f;
        float turn = player.YRot * Mth.DegToRad;
        double side = isLeft ? Push : -Push;
        player.Push(Mth.Cos(turn) * side, 0.0, Mth.Sin(turn) * side);
        motion.LastStepTick = player.TickCount;
        motion.IsStepRecharging = true;
        Step(player, isLeft);
        return true;
    }

    internal static void Step(Player player, bool isLeft)
    {
        player.Level.PlaySound(player, player.X, player.Y, player.Z, TwilightSounds.SideStep, player.GetSoundSource(),
            1.0f, player.GetVoicePitch(), TwilightSounds.Range);
        BeatWings(player, isLeft);
    }

    internal static void BeatWings(Player player, bool isLeft)
    {
        GearMotion motion = GearMotion.Of(player);
        motion.Move = isLeft ? GearMove.StepLeft : GearMove.StepRight;
        motion.MoveEndTick = player.TickCount + WingTicks;
    }

    internal static void Recharge(Player player, GearMotion motion)
    {
        if (!motion.IsStepRecharging || player.TickCount - motion.LastStepTick <= RechargeTicks)
            return;
        motion.IsStepRecharging = false;
        if (Upgrades.SideStep.IsWorking(player))
            player.Level.PlaySound(player, player.X, player.Y, player.Z, TwilightSounds.SideStepReady,
                player.GetSoundSource(), 1.0f, player.GetVoicePitch(), TwilightSounds.Range);
    }
}
