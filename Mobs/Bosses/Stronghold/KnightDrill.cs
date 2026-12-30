using System;
using System.Collections.Generic;
using ArcTwilightForest.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.Stronghold;

internal sealed class KnightDrill
{
    private const int ClippingInterval = 20;
    private const int ThrowInterval = 4;
    private const float SmallCircle = 2.5f;
    private const float LargeCircle = 8.5f;
    private const float CircleSpeed = 2.0f;
    private const float KnightSpacing = 60.0f;
    private const float RowSpacing = 3.0f;
    private const float RowStart = -7.5f;
    private const float SweepReach = 7.0f;
    private const int SweepRest = 60;
    private const float SweepTicks = 120.0f;
    private const double ChargeSpeed = 2.0;

    private static readonly int[] s_durations = { 90, 180, 90, 180, 90, 180, 180, 180, 180, 10, 50, 50 };

    private static readonly KnightFormation[] s_choices =
    {
        KnightFormation.SmallClockwise, KnightFormation.SmallAnticlockwise, KnightFormation.SmallAnticlockwise,
        KnightFormation.SweepSouth, KnightFormation.SweepNorth, KnightFormation.SweepEast, KnightFormation.SweepWest,
        KnightFormation.SmallClockwise
    };

    private readonly KnightPhantom _knight;

    internal KnightDrill(KnightPhantom knight) => _knight = knight;

    internal KnightFormation Formation { get; private set; }

    internal int Progress { get; private set; }

    internal BlockPos ChargeSpot { get; set; }

    internal void Load(int formation, int progress)
    {
        Formation = (KnightFormation)Math.Clamp(formation, 0, s_durations.Length - 1);
        Progress = progress;
    }

    internal void Tick()
    {
        _knight.NoPhysics = Progress % ClippingInterval != 0;
        if (++Progress >= s_durations[(int)Formation])
            Advance();
        Vector3d spot = GetDestination();
        _knight.MoveControl.SetWantedPosition(spot.X, spot.Y, spot.Z, _knight.IsCharging ? ChargeSpeed : 1.0);
        if (_knight.GetTarget() is not { } target)
            return;
        if (Formation == KnightFormation.ChargeStart)
            ChargeSpot = _knight.Home.Contains(_knight)
                ? new BlockPos(target.XOld, target.YOld, target.ZOld)
                : _knight.Home.Center.Value;
        else if (Formation == KnightFormation.Charge && Progress % ThrowInterval == 0)
            KnightArms.Throw(_knight, target);
    }

    private void Switch(KnightFormation formation)
    {
        Formation = formation;
        Progress = 0;
        _knight.UpdateNumber();
        _knight.IsCharging = formation is KnightFormation.ChargeStart or KnightFormation.Charge;
    }

    private void Advance()
    {
        List<KnightPhantom> knights = _knight.FindComrades();
        switch (Formation)
        {
            case KnightFormation.ChargeStart:
                Switch(KnightFormation.Charge);
                break;
            case KnightFormation.Charge when knights.Count > 1:
                Switch(KnightFormation.Waiting);
                break;
            case KnightFormation.Charge:
                KnightArms.Hold(_knight, _knight.GetRandom().NextInt(KnightArms.Kinds));
                Switch(KnightFormation.ChargeStart);
                break;
            case KnightFormation.Waiting when knights.Count > 1:
                KnightDrill example = knights[1].Drill;
                int progress = example.Progress;
                Switch(example.Formation);
                Progress = progress;
                break;
            case KnightFormation.Waiting:
                Switch(KnightFormation.ChargeStart);
                break;
            default:
                if (IsLeader(knights))
                    Command(knights);
                break;
        }
    }

    private void Command(List<KnightPhantom> knights)
    {
        Switch(s_choices[_knight.GetRandom().NextInt(s_choices.Length)]);
        bool isAnyCharging = false;
        foreach (KnightPhantom knight in knights)
        {
            if (knight.IsCharging)
                isAnyCharging = true;
            else if (knight != _knight)
                knight.Drill.Switch(Formation);
        }

        if (!isAnyCharging)
            knights[_knight.GetRandom().NextInt(knights.Count)].Drill.Switch(KnightFormation.ChargeStart);
    }

    private bool IsLeader(List<KnightPhantom> knights)
    {
        foreach (KnightPhantom knight in knights)
            if (knight.Number < _knight.Number)
                return false;
        return true;
    }

    private Vector3d GetDestination()
    {
        if (!_knight.Home.IsIn(_knight.Level))
            _knight.Settle(new BlockPos(_knight));
        BlockPos center = _knight.Home.Center.Value;
        var middle = new Vector3d(center.X, center.Y + Math.Cos(Progress / 7.0 + _knight.Number), center.Z);
        return Formation switch
        {
            KnightFormation.LargeClockwise => middle + Circle(LargeCircle, 1.0f),
            KnightFormation.SmallClockwise => middle + Circle(SmallCircle, 1.0f),
            KnightFormation.LargeAnticlockwise => middle + Circle(LargeCircle, -1.0f),
            KnightFormation.SmallAnticlockwise => middle + Circle(SmallCircle, -1.0f),
            KnightFormation.SweepSouth => middle + new Vector3d(GetRow(), 0.0, GetSweep()),
            KnightFormation.SweepNorth => middle + new Vector3d(GetRow(), 0.0, -GetSweep()),
            KnightFormation.SweepEast => middle + new Vector3d(GetSweep(), 0.0, GetRow()),
            KnightFormation.SweepWest => middle + new Vector3d(-GetSweep(), 0.0, GetRow()),
            KnightFormation.Hover or KnightFormation.ChargeStart => Hover(middle),
            KnightFormation.Charge when KnightArms.HasSword(_knight) => new Vector3d(ChargeSpot.X, ChargeSpot.Y,
                ChargeSpot.Z),
            KnightFormation.Charge => Hover(middle),
            _ => middle
        };
    }

    private Vector3d Circle(float radius, float way)
    {
        float angle = (Progress * CircleSpeed * way + KnightSpacing * _knight.Number) * Mth.DegToRad;
        return new Vector3d(Mth.Cos(angle) * radius, 0.0, Mth.Sin(angle) * radius);
    }

    private float GetRow() => _knight.Number * RowSpacing + RowStart;

    private float GetSweep() =>
        Math.Max(Progress - SweepRest, 0) / SweepTicks * 2.0f * SweepReach - SweepReach;

    private Vector3d Hover(Vector3d middle)
    {
        double x = middle.X - _knight.XOld;
        double z = middle.Z - _knight.ZOld;
        double distance = Math.Sqrt(x * x + z * z);
        return distance > LargeCircle
            ? middle + new Vector3d(x / distance * LargeCircle, 0.0, z / distance * LargeCircle)
            : new Vector3d(_knight.XOld, middle.Y, _knight.ZOld);
    }
}
