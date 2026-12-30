using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Bosses.DarkTower;

internal sealed class TrapPatrolGoal : Goal
{
    private const double Arrived = 1.0;
    private const double Lost = 3600.0;
    private const int Altitude = 20;
    private const int Orbit = 20;

    private readonly UrGhast _ghast;
    private readonly List<BlockPos> _stops = new();
    private int _visited;

    internal TrapPatrolGoal(UrGhast ghast)
    {
        _ghast = ghast;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "TrapPatrol";

    public override bool CanUse()
    {
        MoveControl control = _ghast.GetMoveControl();
        return !control.HasWanted() ||
               _ghast.DistanceToSqr(control.WantedX, control.WantedY, control.WantedZ) is < Arrived or > Lost;
    }

    public override bool CanContinueToUse() => false;

    public override void Start()
    {
        FindStops();
        if (_visited >= _stops.Count)
        {
            _visited = 0;
            if (!_ghast.Ring.IsGuarded())
                _ghast.Ring.CallGhastlings();
        }

        BlockPos stop = _stops[_visited++];
        _ghast.GetMoveControl().SetWantedPosition(stop.X, stop.Y + (_ghast.Home.Center == null ? 0 : Altitude), stop.Z,
            1.0);
        _ghast.NoPhysics = false;
    }

    private void FindStops()
    {
        _stops.Clear();
        _stops.AddRange(_ghast.Ring.Traps);
        bool hasTraps = _stops.Count > 0;
        BlockPos lookout = _ghast.Lookout;
        if (!hasTraps)
            for (int i = 0; i < 4; ++i)
                _stops.Add(lookout.Relative(Direction.From2DDataValue(i), Orbit));
        for (int i = _stops.Count - 1; i > 0; --i)
        {
            int other = _ghast.GetRandom().NextInt(i + 1);
            (_stops[i], _stops[other]) = (_stops[other], _stops[i]);
        }

        if (!hasTraps)
            _stops.Add(lookout);
    }
}
