using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Bosses.AuroraPalace;

internal abstract class HoverGoal : Goal
{
    protected const double SeekReach = 1.0;
    private const int Attempts = 100;
    private const double Drift = 0.05;
    private const double Climb = 0.1;

    private readonly QueenPhase _phase;
    private readonly float _height;
    private readonly float _radius;
    private bool _isResting;
    private bool _isDone;

    protected HoverGoal(SnowQueen queen, QueenPhase phase, float height, float radius)
    {
        Queen = queen;
        _phase = phase;
        _height = height;
        _radius = radius;
        SetRequiredControlFlags(1 | 2);
    }

    protected SnowQueen Queen { get; }
    protected double SpotX { get; private set; }
    protected double SpotY { get; set; }
    protected double SpotZ { get; private set; }

    public override bool CanUse() =>
        Queen.Phase == _phase && Queen.GetTarget() is { } target && target.IsAlive();

    public override bool CanContinueToUse() => !_isDone && CanUse();

    public override void Start()
    {
        _isDone = false;
        _isResting = false;
        PickSpot(Queen.GetTarget());
    }

    public override void Tick()
    {
        _isResting = !_isResting;
        if (!_isResting)
            return;
        _isDone = !Continues();
        if (!_isDone && Queen.GetTarget() is { } target)
            Act(target);
    }

    protected abstract bool Continues();

    protected abstract void Act(LivingEntity target);

    protected virtual void PickSpot(LivingEntity target)
    {
        bool isSeen = Queen.GetSensing().CanSee(target);
        for (int i = 0; i < Attempts; ++i)
        {
            SpotX = target.X + Scatter();
            SpotY = target.Y + _height;
            SpotZ = target.Z + Scatter();
            if (isSeen && IsFree())
                return;
        }
    }

    protected bool IsNear(double reachSqr) => Queen.DistanceToSqr(SpotX, SpotY, SpotZ) <= reachSqr;

    protected void DriftToSpot(double lift, double nearest)
    {
        double x = SpotX - Queen.X;
        double y = SpotY - Queen.Y;
        double z = SpotZ - Queen.Z;
        double distance = Math.Sqrt(x * x + y * y + z * z);
        if (distance > nearest)
            Queen.Push(x / distance * Drift, y / distance * Climb + lift, z / distance * Drift);
    }

    protected void Watch(LivingEntity target, float turn)
    {
        Queen.LookAt(target, turn, turn);
        Queen.GetLookControl().SetLookAt(target, turn, turn);
    }

    private float Scatter() => (Queen.GetRandom().NextFloat() - Queen.GetRandom().NextFloat()) * _radius;

    private bool IsFree()
    {
        double half = Queen.BbWidth / 2.0;
        AABB box = AABB.NewTemp(SpotX - half, SpotY, SpotZ - half, SpotX + half, SpotY + Queen.BbHeight, SpotZ + half);
        return Queen.Level.GetCollisionAABBs(Queen, box, false, false, false).Count == 0 &&
               Queen.Level.GetEntitiesOfClass(typeof(LivingEntity), box).TrueForAll(entity => entity == Queen);
    }
}
