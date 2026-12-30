using System;
using ConsolesForever.Util.Math;
using ConsolesForever.Core;
using ArcTwilightForest.Geometry;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals;

internal sealed class ChargeGoal : Goal
{
    private const double NearestSqr = 16.0;
    private const double FarthestSqr = 64.0;
    private const int Chance = 10;
    private const int ShortestWindup = 15;
    private const int WindupSpread = 30;
    private const float WindupStride = 0.8f;
    private const double Overshoot = 2.1;
    private const float HeadTurn = 10.0f;
    private const double BreakMargin = 0.75;
    private const double BreakHeadroom = 0.15;

    private readonly PathfinderMob _mob;
    private readonly double _speed;
    private LivingEntity _target;
    private double _x;
    private double _y;
    private double _z;
    private int _windup;
    private bool _hasAttacked;

    internal ChargeGoal(PathfinderMob mob, double speed)
    {
        _mob = mob;
        _speed = speed;
        SetRequiredControlFlags(1 | 2);
    }

    internal double ExtraRangeSqr { get; init; }
    internal double ReachSqr { get; init; }
    internal bool BreaksBlocks { get; init; }

    public override string GetName() => "Charge";

    public override bool CanUse()
    {
        _target = _mob.GetTarget();
        if (_target == null || !_mob.OnGround || !IsWithinRange(_mob.DistanceToSqr(_target)) ||
            !_mob.GetSensing().CanSee(_target) || _mob.GetRandom().NextInt(Chance) != 0)
            return false;
        double x = _target.X - _mob.X;
        double z = _target.Z - _mob.Z;
        double distance = Math.Sqrt(x * x + z * z);
        double stretch = distance > 0.0 ? (distance + Overshoot) / distance : 0.0;
        _x = _mob.X + x * stretch;
        _y = _target.Y;
        _z = _mob.Z + z * stretch;
        return true;
    }

    public override void Start()
    {
        _windup = ShortestWindup + _mob.GetRandom().NextInt(WindupSpread);
        _mob.SetSprinting(true);
    }

    public override bool CanContinueToUse() => _windup > 0 || !_mob.GetNavigation().IsDone();

    public override void Tick()
    {
        _mob.GetLookControl().SetLookAt(_x, _y - 1.0, _z, HeadTurn, _mob.GetMaxHeadXRot());
        if (_windup > 0)
            WindUp();
        else if (BreaksBlocks && Griefing.IsAllowed(_mob.Level))
            BreakThrough();
        if (_hasAttacked || !IsInReach())
            return;
        _hasAttacked = true;
        _mob.DoHurtTarget(_target);
    }

    public override void Stop()
    {
        _windup = 0;
        _target = null;
        _hasAttacked = false;
        _mob.SetSprinting(false);
        SetCharging(false);
    }

    private void WindUp()
    {
        if (--_windup == 0)
        {
            _mob.GetNavigation().MoveTo(_x, _y, _z, _speed);
            return;
        }

        _mob.AnimationSpeed += WindupStride;
        SetCharging(true);
    }

    private void SetCharging(bool isCharging)
    {
        if (_mob is ICharger charger)
            charger.IsCharging = isCharging;
    }

    private bool IsWithinRange(double distanceSqr) =>
        distanceSqr >= NearestSqr + ExtraRangeSqr && distanceSqr <= FarthestSqr + ExtraRangeSqr;

    private void BreakThrough()
    {
        AABB box = _mob.BoundingBox;
        var low = new BlockPos(box.MinX - BreakMargin, box.MinY, box.MinZ - BreakMargin);
        var high = new BlockPos(box.MaxX + BreakMargin, box.MaxY + BreakHeadroom, box.MaxZ + BreakMargin);
        if (!_mob.Level.HasChunksAt(low, high))
            return;
        foreach (BlockPos pos in BlockBox.Each(low, high))
            if (Griefing.CanBreak(_mob.Level, pos, _mob.Level.GetBlockState(pos)))
                _mob.Level.DestroyBlock(pos, true);
    }

    private bool IsInReach()
    {
        double distanceSqr = _mob.DistanceToSqr(_target.X, _target.BoundingBox.MinY, _target.Z);
        if (ReachSqr > 0.0)
            return distanceSqr <= ReachSqr;
        float width = _mob.BbWidth * 2.0f;
        return distanceSqr <= width * width + _target.BbWidth;
    }
}
