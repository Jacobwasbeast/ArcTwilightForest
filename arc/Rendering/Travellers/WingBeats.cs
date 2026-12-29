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

    internal static WingBeat Find(LivingEntity wearer, float legSwing)
    {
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
}
