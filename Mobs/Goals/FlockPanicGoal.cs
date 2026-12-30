using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class FlockPanicGoal<T> : Goal where T : PathfinderMob, IPanicking
{
    private const double Range = 4.0;
    private const double HeightRange = 2.0;
    private const int FleeRange = 5;
    private const int FleeHeight = 4;
    private const int FleeTicks = 40;
    private const int RestTicks = 20;

    private readonly T _mob;
    private readonly double _speed;
    private Vec3 _refuge;
    private int _timer;

    internal FlockPanicGoal(T mob, double speed)
    {
        _mob = mob;
        _speed = speed;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "FlockPanic";

    public override bool CanUse()
    {
        if (_timer <= 0 && !SeesDeath())
            return false;
        _refuge = RandomPos.GetPos(_mob, FleeRange, FleeHeight);
        return _refuge != null;
    }

    public override void Start()
    {
        _timer = FleeTicks;
        _mob.GetNavigation().MoveTo(_refuge.X, _refuge.Y, _refuge.Z, _speed);
        _mob.IsPanicked = true;
    }

    public override bool CanContinueToUse() => _timer > 0 && !_mob.GetNavigation().IsDone();

    public override void Tick() => --_timer;

    public override void Stop()
    {
        _timer -= RestTicks;
        _mob.IsPanicked = false;
    }

    private bool SeesDeath()
    {
        foreach (Entity entity in _mob.Level.GetEntitiesOfClass(typeof(T),
                     _mob.BoundingBox.Grow(Range, HeightRange, Range)))
            if (((LivingEntity)entity).DeathTime > 0)
                return true;
        return false;
    }
}
