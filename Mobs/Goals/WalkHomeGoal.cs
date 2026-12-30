using ConsolesForever.Core;
using ConsolesForever.Entities.Ai;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class WalkHomeGoal : Goal
{
    private const int Reach = 16;
    private const int Climb = 7;

    private readonly PathfinderMob _mob;
    private readonly HomeArea _home;
    private readonly double _speed;
    private double _x;
    private double _y;
    private double _z;

    internal WalkHomeGoal(PathfinderMob mob, double speed)
    {
        _mob = mob;
        _home = ((IHomebound)mob).Home;
        _speed = speed;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "WalkHome";

    public override bool CanUse()
    {
        if (_home.Center is not { } center || _home.Contains(_mob))
            return false;
        Vec3 spot = RandomPos.GetPosTowards(_mob, Reach, Climb,
            Vec3.NewTemp(center.X + 0.5, center.Y, center.Z + 0.5));
        if (spot == null)
            return false;
        _x = spot.X;
        _y = spot.Y;
        _z = spot.Z;
        return true;
    }

    public override bool CanContinueToUse() => !_mob.GetNavigation().IsDone();

    public override void Start()
    {
        _mob.GetNavigation().Stop();
        _mob.GetNavigation().MoveTo(_x, _y, _z, _speed);
    }
}
