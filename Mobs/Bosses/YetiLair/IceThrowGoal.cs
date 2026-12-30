using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Ai.Goals.Combat;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

internal sealed class IceThrowGoal : RangedAttackGoal
{
    private const int Interval = 40;
    private const float Range = 40.0f;
    private const double NearestSqr = 16.0;
    private const int RefusalChance = 50;

    internal IceThrowGoal(AlphaYeti yeti) : base(yeti, yeti, 1.0, Interval, Range)
    {
    }

    public override string GetName() => "IceThrow";

    public override bool CanUse()
    {
        return Mob.GetRandom().NextInt(RefusalChance) > 0 && Mob.GetTarget() is { } target &&
               Mob.DistanceToSqr(target) >= NearestSqr && base.CanUse();
    }
}
