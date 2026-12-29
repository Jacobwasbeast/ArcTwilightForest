using ArcTwilightForest.Travellers.Moves;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Rendering.Travellers;

internal static class WingBeats
{
    private const float TenDegrees = 0.17453293f;
    private const float WideSwing = 15.0f;
    private const float NarrowSwing = 8.0f;
    private const float LongFall = 2.3f;
    private const float WalkingLegs = 0.1f;

    private static readonly WingBeat s_idle = new(20.0f, TenDegrees * 3.0f, -0.6f, -0.3f, WideSwing);
    private static readonly WingBeat s_walk = s_idle with { PhaseTicks = 4.0f };
    private static readonly WingBeat s_ride = s_idle with { PhaseTicks = 10.0f };
    private static readonly WingBeat s_swim = new(17.0f, TenDegrees * 4.0f, -1.0f, -0.5f, WideSwing);
    private static readonly WingBeat s_slowFall = new(17.0f, TenDegrees * 5.0f, -1.1f, -0.1f, WideSwing);
    private static readonly WingBeat s_fastFall = new(2.0f, TenDegrees * 4.0f, -1.1f, -0.3f, NarrowSwing);
    private static readonly WingBeat s_sprint = new(2.0f, TenDegrees * 3.0f, -0.3f, 0.0f, WideSwing);

    private static readonly WingBeat s_doubleJump = new(0.0f, -0.4f, -0.8f, -0.1f, WideSwing, 3.0f);
    private static readonly WingBeat s_stepLeft =
        new(2.0f, TenDegrees * 3.0f, -0.6f, 0.0f, WideSwing) { IsSideways = true, LeftTurn = -0.4f };
    private static readonly WingBeat s_stepRight = s_stepLeft with { RightTurn = 0.4f, LeftTurn = 0.6f };

    internal static WingBeat Find(LivingEntity wearer, float legSwing)
    {
        if (wearer is Player mover && FindMove(mover) is { } move)
            return move;
        if (wearer.IsPassenger())
            return s_ride;
        if (wearer.IsSwimming())
            return s_swim;
        bool isFlying = wearer is Player player && player.Abilities.Flying;
        if (!wearer.OnGround && !wearer.IsInWater() && !wearer.IsInLava() && !isFlying)
            return wearer.FallDistance > LongFall ? s_fastFall : s_slowFall;
        if (wearer.IsSprinting())
            return s_sprint;
        return legSwing > WalkingLegs ? s_walk : s_idle;
    }

    private static WingBeat? FindMove(Player player)
    {
        GearMotion motion = GearMotion.Of(player);
        if (player.TickCount >= motion.MoveEndTick)
            return null;
        return motion.Move switch
        {
            GearMove.StepLeft => s_stepLeft,
            GearMove.StepRight => s_stepRight,
            _ => player.OnGround ? null : s_doubleJump
        };
    }
}
