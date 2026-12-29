using System;
using System.Collections.Generic;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class FlockTogetherGoal<T> : Goal where T : Mob
{
    private const double Range = 16.0;
    private const double HeightRange = 4.0;
    private const double Farthest = 256.0;
    private const double Nearest = 25.0;
    private const int LargestFlock = 5;
    private const int Chance = 40;
    private const int PathInterval = 10;

    private readonly T _mob;
    private readonly double _speed;
    private readonly Func<bool> _isWilling;
    private double _x;
    private double _y;
    private double _z;
    private int _timer;

    internal FlockTogetherGoal(T mob, double speed, Func<bool> isWilling)
    {
        _mob = mob;
        _speed = speed;
        _isWilling = isWilling;
    }

    public override string GetName() => "FlockTogether";

    public override bool CanUse()
    {
        if (!_isWilling() || _mob.GetRandom().NextInt(Chance) != 0)
            return false;
        List<Entity> flock = _mob.Level.GetEntitiesOfClass(typeof(T),
            _mob.BoundingBox.Grow(Range, HeightRange, Range));
        if (flock.Count is 0 or > LargestFlock)
            return false;
        _x = 0.0;
        _y = 0.0;
        _z = 0.0;
        foreach (Entity member in flock)
        {
            _x += member.X / flock.Count;
            _y += member.Y / flock.Count;
            _z += member.Z / flock.Count;
        }

        return _mob.DistanceToSqr(_x, _y, _z) >= Nearest;
    }

    public override bool CanContinueToUse() => _mob.DistanceToSqr(_x, _y, _z) is >= Nearest and <= Farthest;

    public override void Start() => _timer = 0;

    public override void Tick()
    {
        if (--_timer > 0)
            return;
        _timer = PathInterval;
        _mob.GetNavigation().MoveTo(_x, _y, _z, _speed);
    }
}
