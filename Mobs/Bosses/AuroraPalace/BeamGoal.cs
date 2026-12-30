using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Mobs.Bosses.AuroraPalace;

internal sealed class BeamGoal : HoverGoal
{
    private const float Height = 3.0f;
    private const float Radius = 4.0f;
    private const double Lift = 0.045;
    private const double Slack = 0.5;
    private const double Sinking = 0.05;
    private const float SeekingTurn = 20.0f;
    private const float AimingTurn = 1.0f;
    private const int HoverTime = 80;
    private const int BeamTime = 100;
    private const double Range = 20.0;
    private const double Middle = 10.0;

    private int _seekTime;
    private int _hoverTime;
    private int _beamTime;
    private double _floor;
    private bool _isInPosition;

    internal BeamGoal(SnowQueen queen) : base(queen, QueenPhase.Beam, Height, Radius)
    {
    }

    public override string GetName() => "QueenBeam";

    public override void Stop()
    {
        _seekTime = 0;
        _hoverTime = 0;
        _beamTime = 0;
        _isInPosition = false;
        Queen.IsBreathing = false;
    }

    protected override bool Continues() => _seekTime < HoverTime && _beamTime < BeamTime;

    protected override void Act(LivingEntity target)
    {
        if (IsNear(SeekReach))
            _isInPosition = true;
        if (_isInPosition)
            ++_hoverTime;
        else
            ++_seekTime;
        if (_hoverTime >= HoverTime)
        {
            ++_beamTime;
            Queen.IsBreathing = true;
            Breathe();
            SpotY = Math.Max(SpotY - Sinking, _floor);
        }

        DriftToSpot(Lift, Slack);
        Watch(target, _isInPosition ? AimingTurn : SeekingTurn);
    }

    protected override void PickSpot(LivingEntity target)
    {
        base.PickSpot(target);
        _floor = target.Y;
        _seekTime = 0;
    }

    private void Breathe()
    {
        Vec3 look = Queen.GetViewVector(1.0f);
        AABB area = Queen.BoundingBox.Move(look.X * Middle, look.Y * Middle, look.Z * Middle).Grow(Range);
        if (SightLine.FindPrey(Queen, Range, area) is { } victim)
            Queen.BreatheOn(victim);
    }
}
