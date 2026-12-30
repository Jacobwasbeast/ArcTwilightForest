using ConsolesForever.Entities.Ai.Control;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Mobs.Goals.Flight;

internal sealed class FloatAroundGoal : Goal
{
    private const double Speed = 0.5;
    private const double Range = 16.0;
    private const double Arrived = 1.0;
    private const double Lost = 3600.0;

    private readonly Mob _mob;
    private readonly HomeArea _home;

    internal FloatAroundGoal(Mob mob)
    {
        _mob = mob;
        _home = ((IHomebound)mob).Home;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "FloatAround";

    public override bool CanUse()
    {
        if (_mob.GetTarget() != null || !_home.Contains(_mob))
            return false;
        MoveControl control = _mob.GetMoveControl();
        return _mob.DistanceToSqr(control.WantedX, control.WantedY, control.WantedZ) is < Arrived or > Lost;
    }

    public override bool CanContinueToUse() => false;

    public override void Start() =>
        _mob.GetMoveControl().SetWantedPosition(_mob.X + Scatter(), _mob.Y + Scatter(), _mob.Z + Scatter(), Speed);

    private double Scatter() => (_mob.GetRandom().NextDouble() * 2.0 - 1.0) * Range;
}
