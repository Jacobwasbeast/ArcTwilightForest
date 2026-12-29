using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Goals.Flight;

internal sealed class FlyHomeGoal : Goal
{
    private const int Scatter = 5;

    private readonly Mob _mob;
    private readonly HomeArea _home;
    private readonly double _speed;

    internal FlyHomeGoal(Mob mob, double speed)
    {
        _mob = mob;
        _home = ((IHomebound)mob).Home;
        _speed = speed;
        SetRequiredControlFlags(1);
    }

    public override string GetName() => "FlyHome";

    public override bool CanUse() => _mob.GetTarget() == null && !_home.Contains(_mob);

    public override bool CanContinueToUse() => false;

    public override void Start()
    {
        if (_home.Center is not { } center)
            return;
        Random random = _mob.GetRandom();
        _mob.GetMoveControl().SetWantedPosition(center.X + random.NextInt(Scatter),
            center.Y + random.NextInt(Scatter), center.Z + random.NextInt(Scatter), _speed);
    }
}
